# Android SAF and game library

`tools/android/Export-Android.ps1` (see [the build guide](../../README.md)) builds the debug AAR with the Godot Android template's Gradle wrapper and compiles against that template's `classes.jar`. AARs are cached outside the checkout by plugin source, Godot compile classes and Gradle wrapper version.

Godot registers `OmeSaf` as a v2 singleton. The Android game library uses the system picker for game directories and save ZIPs. It copies a selected tree into app storage, verifies the catalog and archive ranges, then publishes the installation and active game. The startup page and in-game shortcut bar both open the library.

Save export captures the running profile at a VM boundary. Import checks the ZIP's manifest, sizes, SHA-256 hashes and game ID. The confirmation action checks the archive again while the profile run lock is held at a VM boundary, validates native saves, captures the previous save set and applies the archive. Recovery completes a published import after an interruption. The game restarts to load the recovered profile.
