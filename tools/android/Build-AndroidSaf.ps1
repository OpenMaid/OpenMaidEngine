[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Source,
    [Parameter(Mandatory)][string]$Workspace,
    [Parameter(Mandatory)][string]$GodotAar,
    [Parameter(Mandatory)][string]$GradleWrapper,
    [Parameter(Mandatory)][string]$Cache
)

$ErrorActionPreference = 'Stop'
[IO.Directory]::CreateDirectory($Workspace) | Out-Null
$files = Get-ChildItem -LiteralPath $Source -Recurse -File | Where-Object {
    $_.Extension -in '.gradle', '.properties', '.pro', '.java', '.xml' -and
    [IO.Path]::GetRelativePath($Source, $_.FullName) -notmatch '(^|[/\\])(build|\.gradle)([/\\]|$)'
} | Sort-Object FullName
$inputs = foreach ($file in $files) {
    $relative = [IO.Path]::GetRelativePath($Source, $file.FullName).Replace('\', '/')
    '{0} {1}' -f $relative, (Get-FileHash -LiteralPath $file.FullName).Hash
}
$godot = [IO.Compression.ZipFile]::OpenRead($GodotAar)
try {
    $classes = $godot.GetEntry('classes.jar').Open()
    try { $inputs += 'Godot ' + (Get-FileHash -InputStream $classes).Hash }
    finally { $classes.Dispose() }
    $inputs += 'Gradle ' + (Get-FileHash -LiteralPath (Join-Path (Split-Path -Parent $GradleWrapper) 'gradle/wrapper/gradle-wrapper.properties')).Hash
    $key = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($inputs -join "`n")))
    $cached = Join-Path $Cache "$key/saf-debug.aar"
    if ((Test-Path -LiteralPath $cached -PathType Leaf) -and (Get-Item -LiteralPath $cached).Length -gt 0) {
        Write-Host "Using cached SAF AAR $cached"
        return $cached
    }
    $jar = Join-Path $Workspace 'godot-template-classes.jar'
    [IO.Compression.ZipFileExtensions]::ExtractToFile($godot.GetEntry('classes.jar'), $jar)
}
finally { $godot.Dispose() }

foreach ($file in $files) {
    $target = Join-Path $Workspace ([IO.Path]::GetRelativePath($Source, $file.FullName))
    [IO.Directory]::CreateDirectory((Split-Path -Parent $target)) | Out-Null
    Copy-Item -LiteralPath $file.FullName -Destination $target
}
$gradleArgs = @('-p', $Workspace, '--no-daemon', ':saf:assembleDebug', "-PgodotClasses=$jar")
& $GradleWrapper @gradleArgs --offline | Out-Host
if ($LASTEXITCODE -ne 0) {
    Write-Host 'Retrying the SAF build with Gradle dependency downloads enabled.'
    & $GradleWrapper @gradleArgs | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "SAF AAR build failed with exit code $LASTEXITCODE." }
}
$built = Join-Path $Workspace 'saf/build/outputs/aar/saf-debug.aar'
[IO.Directory]::CreateDirectory((Split-Path -Parent $cached)) | Out-Null
$pending = "$cached.$([Guid]::NewGuid().ToString('N')).tmp"
try {
    Copy-Item -LiteralPath $built -Destination $pending
    [IO.File]::Move($pending, $cached, $true)
}
finally { [IO.File]::Delete($pending) }
return $cached
