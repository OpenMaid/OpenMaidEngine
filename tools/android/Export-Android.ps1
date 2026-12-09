#Requires -Version 7.4
[CmdletBinding()]
param(
    [ValidateSet('x86_64', 'arm64-v8a', 'universal')]
    [string]$Arch = 'x86_64',
    [Parameter(Mandatory)]
    [string]$Output,
    [Parameter(Mandatory)]
    [string]$NativeLibsDir,
    [string]$Python = $env:OME_PYTHON
)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
$apk = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
$nativeRoot = (Resolve-Path -LiteralPath $NativeLibsDir).Path
if ([IO.Path]::GetExtension($apk) -ine '.apk' -or (Test-Path -LiteralPath $apk -PathType Container)) {
    throw 'Output must be an APK file path.'
}

function Require-File([string]$Path, [string]$Description) {
    if (!(Test-Path -LiteralPath $Path -PathType Leaf)) { throw "$Description is missing at $Path" }
}

function Copy-Source([string]$RelativePath) {
    $source = Join-Path $repo $RelativePath
    $target = Join-Path $stage $RelativePath
    [IO.Directory]::CreateDirectory((Split-Path -Parent $target)) | Out-Null
    Copy-Item -LiteralPath $source -Destination $target
}

$godot = $env:OME_GODOT_CONSOLE
if (!$godot) {
    $godot = (Get-Command 'Godot_v4.7-stable_mono_win64_console.exe' -CommandType Application -ErrorAction SilentlyContinue |
        Select-Object -First 1).Source
}
if (!$godot) { throw 'Set OME_GODOT_CONSOLE to the Godot 4.7 .NET console executable.' }
Require-File $godot 'Godot console'
$godot = (Resolve-Path -LiteralPath $godot).Path
$version = ((& $godot --version) -join '').Trim()
if ($LASTEXITCODE -ne 0 -or $version -notmatch '^4\.7\.stable\.mono(?:\.|$)') {
    throw "Godot 4.7 stable .NET is required. Found '$version'."
}
$templateVersion = '4.7.stable.mono'
$godotDirectory = Split-Path -Parent $godot
$editorData = Join-Path $env:APPDATA 'Godot'
if ((Test-Path -LiteralPath (Join-Path $godotDirectory '_sc_')) -or
    (Test-Path -LiteralPath (Join-Path $godotDirectory '._sc_'))) {
    $editorData = Join-Path $godotDirectory 'editor_data'
}
$template = Join-Path $editorData "export_templates/$templateVersion/android_source.zip"
Require-File $template 'Godot .NET Android source template'

$sdk = if ($env:ANDROID_HOME) { $env:ANDROID_HOME } else { $env:ANDROID_SDK_ROOT }
if (!$sdk -or !$env:JAVA_HOME) { throw 'Set JAVA_HOME and ANDROID_HOME (or ANDROID_SDK_ROOT).' }
Require-File (Join-Path $env:JAVA_HOME 'bin/javac.exe') 'JDK'
$signer = Join-Path $sdk 'build-tools/36.1.0/apksigner.bat'
Require-File $signer 'Android SDK apksigner'
$zipalign = Join-Path $sdk 'build-tools/36.1.0/zipalign.exe'
$aapt = Join-Path $sdk 'build-tools/36.1.0/aapt2.exe'
$dexdump = Join-Path $sdk 'build-tools/36.1.0/dexdump.exe'
$llvm = Join-Path $sdk 'ndk/29.0.14206865/toolchains/llvm/prebuilt/windows-x86_64/bin'
$readelf = Join-Path $llvm 'llvm-readelf.exe'
Require-File $readelf 'Android NDK r29 llvm-readelf'

$editorSettings = Join-Path $editorData 'editor_settings-4.7.tres'
Require-File $editorSettings 'Godot editor settings'
$editorConfig = Get-Content -LiteralPath $editorSettings -Raw
foreach ($item in @(@('java_sdk_path', $env:JAVA_HOME), @('android_sdk_path', $sdk))) {
    $key = $item[0]
    $expected = (Resolve-Path -LiteralPath $item[1]).Path.TrimEnd('\', '/')
    $setting = [regex]::Match($editorConfig, "(?m)^export/android/$key\s*=\s*(""(?:[^""\\]|\\.)*"")")
    if (!$setting.Success -or
        [IO.Path]::GetFullPath(($setting.Groups[1].Value | ConvertFrom-Json)).TrimEnd('\', '/') -ine $expected) {
        throw "Set the Godot editor setting export/android/$key to $expected."
    }
}

$pythons = if ($Python) { , @($Python) } else { @('python'), @('python3'), @('py', '-3') }
$pythonCommand = $null
foreach ($candidate in $pythons) {
    $command = (Get-Command $candidate[0] -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1).Source
    if (!$command) { continue }
    $arguments = @($candidate | Select-Object -Skip 1)
    & $command @arguments -c 'import sys; sys.exit(sys.version_info < (3, 11))' *> $null
    if ($LASTEXITCODE -eq 0) {
        $pythonCommand = $command
        $pythonArguments = $arguments
        break
    }
}
if (!$pythonCommand) { throw 'Install Python 3.11 or later, or set -Python or OME_PYTHON to its executable.' }

$abis = switch ($Arch) {
    'universal' { 'x86_64'; 'arm64-v8a' }
    default { $Arch }
}
$nativeFiles = @{}
foreach ($abi in $abis) {
    $rid = if ($abi -eq 'x86_64') { 'android-x64' } else { 'android-arm64' }
    $library = Join-Path $nativeRoot "$rid/libome_movie_ffmpeg.so"
    if (!(Test-Path -LiteralPath $library -PathType Leaf)) {
        $library = Join-Path $nativeRoot "$abi/libome_movie_ffmpeg.so"
    }
    Require-File $library "$abi FFmpeg library"
    if ((Get-Item -LiteralPath $library).Length -eq 0) { throw "Empty native library at $library" }
    $nativeFiles[$abi] = $library
}

$stageParent = [IO.Path]::GetFullPath((Join-Path ([IO.Path]::GetTempPath()) 'ome-android-staging'))
if ($stageParent.StartsWith($repo.TrimEnd('\', '/') + [IO.Path]::DirectorySeparatorChar,
                            [StringComparison]::OrdinalIgnoreCase)) {
    throw 'TEMP must point outside the repository for the isolated Android export.'
}
$stage = Join-Path $stageParent ("$Arch-" + [Guid]::NewGuid().ToString('N').Substring(0, 10))
$project = Join-Path $stage 'android/godot'
$temporaryApk = Join-Path $stage 'OME-debug.apk'
$priorGradle = $env:GRADLE_OPTS
$priorNodeReuse = $env:MSBUILDDISABLENODEREUSE
$priorSharedCompiler = $env:UseSharedCompilation
$previousVersion = $env:OmeVersion
$previousCommit = $env:OmeCommit
[IO.Directory]::CreateDirectory($stage) | Out-Null
$success = $false

Push-Location -LiteralPath $stage
try {
    Write-Host "Android staging directory $stage"
    # Copy tracked engine and tool inputs. Their relative paths drive MSBuild resources and opcode generation.
    $tracked = & git -C $repo -c core.quotePath=false ls-files -- engine mods vm-map ':(glob)tools/*.py'
    if ($LASTEXITCODE -ne 0) { throw 'Could not enumerate the shared source inputs.' }
    foreach ($file in $tracked) { Copy-Source $file }
    foreach ($file in @(
        'global.json', 'Directory.Build.targets',
        'godot/GpuRetainedRenderer.cs', 'godot/GodotTextServerGlyphMaskRasterizer.cs',
        'godot/PortableTextRenderingPolicy.cs', 'godot/OmeRuntimeMetadata.cs', 'godot/PortJson.cs',
        'godot/ShellAssets.cs', 'godot/Win32VirtualKeyTranslator.cs', 'godot/assets/NotoSansJP-Regular.otf'
    )) { Copy-Source $file }

    # Walk just the Android source directories. Generated .godot, Gradle, bin and obj directories stay out.
    foreach ($directory in @('android/godot', 'android/hosting', 'android/godot/assets', 'android/godot/config')) {
        $sourceDir = Join-Path $repo $directory
        foreach ($file in Get-ChildItem -LiteralPath $sourceDir -File) {
            if ($file.Extension -in '.cs', '.csproj', '.sln', '.tscn', '.godot', '.svg', '.json', '.uid') {
                Copy-Source "$directory/$($file.Name)"
            }
        }
    }

    $env:OmeVersion = (& git -C $repo describe --tags --match 'v[0-9]*' --dirty=+ --always).Trim()
    $env:OmeCommit = (& git -C $repo rev-parse --short=12 HEAD).Trim()
    [IO.Directory]::CreateDirectory((Join-Path $stage 'docs')) | Out-Null
    & $pythonCommand @pythonArguments -X utf8 tools/opcodes_build.py --build
    if ($LASTEXITCODE -ne 0) { throw 'Opcode generation failed.' }
    Require-File (Join-Path $stage 'build/opcodes.json') 'Generated opcode metadata'

    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $gradleProject = Join-Path $project 'android/build'
    [IO.Directory]::CreateDirectory($gradleProject) | Out-Null
    [IO.Compression.ZipFile]::ExtractToDirectory($template, $gradleProject)
    [IO.File]::WriteAllText((Join-Path $project 'android/.gdignore'), '')
    [IO.File]::WriteAllText((Join-Path $project 'android/.build_version'), $templateVersion)
    foreach ($abi in $abis) {
        $jni = Join-Path $gradleProject "libs/debug/$abi"
        [IO.Directory]::CreateDirectory($jni) | Out-Null
        Copy-Item -LiteralPath $nativeFiles[$abi] -Destination (Join-Path $jni 'libome_movie_ffmpeg.so')
    }
    $aar = & (Join-Path $PSScriptRoot 'Build-AndroidSaf.ps1') `
        -Source (Join-Path $repo 'android/plugins/ome-saf') -Workspace (Join-Path $stage 'ome-saf') `
        -GodotAar (Join-Path $gradleProject 'libs/debug/godot-lib.template_debug.aar') `
        -GradleWrapper (Join-Path $gradleProject 'gradlew.bat') `
        -Cache (Join-Path $stageParent 'saf-cache')
    $addon = 'android/godot/addons/ome_saf'
    Copy-Source "$addon/plugin.cfg"
    Copy-Source "$addon/export_plugin.gd"
    Copy-Item -LiteralPath $aar -Destination (Join-Path $stage "$addon/saf-debug.aar")

    $preset = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'export_presets.cfg.in') -Raw
    $preset = $preset.Replace('@ARCH@', $Arch).
        Replace('@X64@', ([string]('x86_64' -in $abis)).ToLowerInvariant()).
        Replace('@ARM64@', ([string]('arm64-v8a' -in $abis)).ToLowerInvariant())
    [IO.File]::WriteAllText((Join-Path $project 'export_presets.cfg'), $preset)

    # The 4.7 console wrapper waits for its children. Disable Gradle daemons, MSBuild worker reuse and Roslyn's server.
    $env:GRADLE_OPTS = "$priorGradle -Dorg.gradle.daemon=false".Trim()
    $env:MSBUILDDISABLENODEREUSE = '1'
    $env:UseSharedCompilation = 'false'
    & $godot --headless --path $project --editor --import
    if ($LASTEXITCODE -ne 0) { throw "Godot import failed with exit code $LASTEXITCODE." }
    & $godot --headless --path $project --export-debug "Android $Arch" $temporaryApk
    if ($LASTEXITCODE -ne 0) { throw "Godot export failed with exit code $LASTEXITCODE." }
    Require-File $temporaryApk 'Exported APK'

    $signature = & $signer verify --verbose $temporaryApk
    if ($LASTEXITCODE -ne 0 -or !($signature -match '^Verified using v2 scheme .*: true$')) {
        throw "APK Signature Scheme v2 verification failed. $signature"
    }
    $signature | Out-Host
    & $zipalign -c -P 16 4 $temporaryApk
    if ($LASTEXITCODE -ne 0) { throw 'APK ZIP alignment verification failed.' }
    $manifest = & $aapt dump xmltree --file AndroidManifest.xml $temporaryApk
    if ($LASTEXITCODE -ne 0 -or !($manifest -match 'org\.godotengine\.plugin\.v2\.OmeSaf') -or
        !($manifest -match 'org\.openmaid\.saf\.OmeSafPlugin')) {
        throw 'The APK is missing the Godot v2 SAF plugin registration.'
    }
    $apkContents = [IO.Compression.ZipFile]::OpenRead($temporaryApk)
    try {
        foreach ($abi in $abis) {
            $entry = $apkContents.GetEntry("lib/$abi/libome_movie_ffmpeg.so")
            if ($null -eq $entry -or $entry.Length -eq 0) { throw "The APK is missing the $abi FFmpeg library." }
            $elf = Join-Path $stage "$abi-libome_movie_ffmpeg.so"
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $elf)
            $headers = & $readelf -h -l --dyn-syms --wide $elf
            $machine = if ($abi -eq 'x86_64') { 'X86-64' } else { 'AArch64' }
            $loads = @($headers -match '^\s*LOAD\s')
            $exports = @($headers | Select-String 'FUNC\s+GLOBAL\s+DEFAULT\s+\d+\s+(ome_(?:movie|sound)_\w+)$' |
                ForEach-Object { $_.Matches[0].Groups[1].Value } | Sort-Object)
            $header = Get-Content -LiteralPath (Join-Path $repo 'native/ome_movie_ffmpeg/ome_movie.h') -Raw
            $expected = @([regex]::Matches($header, '\bOME_MOVIE_CALL\s+((?:ome_movie|ome_sound)_\w+)\s*\(') |
                ForEach-Object { $_.Groups[1].Value } | Sort-Object)
            if ($LASTEXITCODE -ne 0 -or !($headers -match "Machine:.*$machine$") -or
                !$loads.Count -or ($loads -notmatch '\s0x4000\s*$') -or
                ($exports -join ' ') -cne ($expected -join ' ')) {
                throw "Invalid machine, 16 KiB ELF alignment or FFmpeg exports in $abi."
            }
            Write-Host "$abi FFmpeg verified with 16 KiB ELF alignment and $($exports.Count) exports."
        }
        $safClass = $false
        foreach ($entry in $apkContents.Entries | Where-Object FullName -Match '^classes\d*\.dex$') {
            $dex = Join-Path $stage $entry.Name
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $dex)
            $match = & $dexdump -f $dex | Select-String "Class descriptor\s*:\s*'Lorg/openmaid/saf/OmeSafPlugin;'"
            if ($LASTEXITCODE -ne 0) { throw "Cannot inspect $($entry.Name)." }
            if ($match) { $safClass = $true; break }
        }
        if (!$safClass) { throw 'The APK DEX files are missing OmeSafPlugin.' }
        $policy = $apkContents.GetEntry('assets/config/japanese-text-rendering.json')
        if ($null -eq $policy -or $policy.Length -eq 0) { throw 'The APK is missing its Japanese text policy.' }
    }
    finally { $apkContents.Dispose() }

    [IO.Directory]::CreateDirectory((Split-Path -Parent $apk)) | Out-Null
    Move-Item -LiteralPath $temporaryApk -Destination $apk -Force
    Write-Host "Verified v2 signature, 16 KiB ZIP alignment, SAF plugin, Japanese text policy and FFmpeg ($($abis -join ', ')) in $apk"
    $success = $true
}
finally {
    Pop-Location
    $env:GRADLE_OPTS = $priorGradle
    $env:MSBUILDDISABLENODEREUSE = $priorNodeReuse
    $env:UseSharedCompilation = $priorSharedCompiler
    $env:OmeVersion = $previousVersion
    $env:OmeCommit = $previousCommit
    if ($success) {
        $resolved = (Resolve-Path -LiteralPath $stage).Path
        if ((Split-Path -Parent $resolved) -eq $stageParent -and $resolved -eq $stage) {
            Remove-Item -LiteralPath $resolved -Recurse -Force
        }
    }
    else { Write-Warning "Export failed. Staged files are available at $stage" }
}
