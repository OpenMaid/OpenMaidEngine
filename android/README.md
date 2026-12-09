# OpenMaidEngine on Android

Build a Debug APK from source on Windows and install it on an Android 7.0 (API 24) or later device with OpenGL ES 3. The APK holds no game data.

## Tools

Built and checked with these versions on Windows 11:

| Tool | Version |
| --- | --- |
| PowerShell | 7.6.5 (7.4 or later) |
| Python | 3.14.7 (3.11 or later) |
| .NET SDK | 10.0.404 (`global.json`) |
| Godot .NET | 4.7 stable, with its .NET export templates |
| JDK | Temurin 17.0.20 |
| Android SDK | Platform 36, Build Tools 36.1.0, Platform Tools |
| Android NDK | r29 (29.0.14206865), Windows package for the export and Linux package for FFmpeg |
| WSL | Ubuntu 24.04, with `curl`, `make`, `nasm`, `python3`, `tar`, `unzip` and `xz-utils` |

Install the SDK packages with the Android command-line tools, in PowerShell:

```powershell
$env:JAVA_HOME = 'C:\path\to\jdk-17'
$env:ANDROID_HOME = 'C:\path\to\android-sdk'
sdkmanager "--sdk_root=$env:ANDROID_HOME" 'platform-tools' 'platforms;android-36' 'build-tools;36.1.0' 'ndk;29.0.14206865'
```

Open Godot once. Install the 4.7 .NET templates with **Editor > Manage Export Templates**, then set **Java SDK Path** and **Android SDK Path** under **Editor Settings > Export > Android** to the same two folders. Keep the debug keystore Godot creates: an update must be signed with the key of the installed APK.

## FFmpeg

Build both ABIs in WSL, from the repository root:

```bash
sudo apt install curl make nasm python3 tar unzip xz-utils
OME_ANDROID_OUTPUT="$HOME/ome-android-native" bash android/native/ffmpeg/build-android.sh
```

The script downloads the pinned FFmpeg source and the Linux NDK, and checks their hashes. To use an NDK r29 you already have, set `ANDROID_NDK_ROOT`. It writes `android-x64/libome_movie_ffmpeg.so` and `android-arm64/libome_movie_ffmpeg.so`.

Copy both folders to Windows. Use a folder outside the repository:

```bash
mkdir -p /mnt/c/ome-android-native
cp -r ~/ome-android-native/android-* /mnt/c/ome-android-native/
```

## Debug APK

With `JAVA_HOME` and `ANDROID_HOME` still set, and `dotnet` and `git` on `PATH`:

```powershell
$env:OME_GODOT_CONSOLE = 'C:\path\to\Godot_v4.7-stable_mono_win64_console.exe'
./tools/android/Export-Android.ps1 -Arch universal -NativeLibsDir C:\ome-android-native -Output C:\ome-android\OME-debug.apk
```

`-Arch` also takes `x86_64` (most emulators) or `arm64-v8a` (most phones); it defaults to `x86_64`. The script takes the first `python`, `python3` or `py -3` of version 3.11 or later; choose another with `-Python` or `OME_PYTHON`.

The export runs in a copy under `TEMP` and checks the signature, 16 KiB alignment, plugin and native libraries of the APK. The first one downloads Gradle, Android and NuGet packages.

## Install

```powershell
adb devices
adb -s <serial> install -r C:\ome-android\OME-debug.apk
```

If Android reports `INSTALL_FAILED_UPDATE_INCOMPATIBLE`, the installed copy has another debug key. Export the saves from its game library before uninstalling it, because uninstalling deletes its games and saves.

## Add a game

Use a complete, legally obtained installation: the folder that holds `SYS4INI.BIN`, with its archives and append files.

- In the app: open the game library, choose **Import game folder**, and pick that folder. The app copies it, so the device needs room for a second copy.
- With `adb`: copy the folder into the app's storage, then choose **Retry scan** or **Rescan**. Start the app once first, so that Android creates the storage.

```powershell
adb -s <serial> push 'C:\Games\MyGame' /sdcard/Android/data/org.openmaid.engine/files/games/
```

The game library can export saves to a ZIP and restore them.

## Interface language

The app's own interface follows the device's language at first: Simplified Chinese on a Chinese device, otherwise English. Change it in the game menu or on the startup error page; the choice is kept. It does not change the game's text. The game library sets each game's text encoding; **Auto** reads the game's own Shift-JIS, or GBK when a translation has put it in the scripts.

## Tests

```powershell
dotnet test android/tests/Ome.Android.Tests.csproj
```

See [the SAF plugin's notes](plugins/ome-saf/INTEGRATION.md) for how imports and save restores work.
