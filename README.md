<img src="assets/manager.png" width="80" alt="Frost icon">

# Frost

Frost is a file manager for Windows and Linux. Browse folders in tabs, compare two locations side by side, and preview files without leaving the keyboard.

[Download the latest release](https://github.com/GhostfazeRel/frost/releases/latest) · [Windows](#windows) · [Linux](#linux) · [Build from source](#build) · [Report a bug](https://github.com/GhostfazeRel/frost/issues)

## Highlights

| Task | How to get started |
| --- | --- |
| Preview a file | Press **Space** for Quick Look or **Alt+P** for the preview pane. |
| Work across folders | Press **Ctrl+\** for split view, **F6** to switch sides and **F5** to copy across. |
| Rename a batch | Select multiple items and press **F2** to replace text, add a prefix or number files. |
| Free up space | Open the **…** menu to find duplicates, locate large files or inspect disk usage. |
| Find a command | Press **Ctrl+Shift+P** and type a few letters. |

## New in 0.4.4

- Windows updates install by themselves: click **Download and install** and Frost reopens as the new version, with no setup questions.
- Fixed black, unreadable names in **What's using space?**, **Find biggest files**, the command palette and **Go to folder** on Windows.
- Files no longer show through behind **What's using space?** on Windows.

[Release notes](docs/release-0.4.4.md)
 · [Tester checklist](docs/tester-checklist.md) · [Previous releases](docs/previous-releases.md)

Full Windows 11 validation is still in progress. The examples below use 0.4.4. If the latest published release is older, substitute its version in the filenames and commands.

## Windows
Download `Frost-Setup-0.4.4.exe` from the [latest release](https://github.com/GhostfazeRel/frost/releases/latest) and run it.
It installs just for you into `%LocalAppData%\Programs\Frost` (no admin rights, no .NET needed), adds a Start menu shortcut
and an entry in Settings > Apps. "Run without installing" starts Frost straight from the setup file.
Requires Windows 10/11 x64 (the acrylic glass effect needs Windows 11).
Windows SmartScreen will warn (unsigned): More info -> Run anyway.
Crashes are logged to `%AppData%\Frost\crash.log`; settings in `%AppData%\Frost\settings.json` (kept when you uninstall).

Uninstall: Settings > Apps > Frost > Uninstall.

### Default file manager
Windows has no official switch for this, so Frost uses the same per-user trick as the Files app. It needs the installed
Frost. When you opt in (setup checkbox, the first-run question, or "…" menu > "Make Frost the default file manager"), Frost adds an
"Open in Frost" verb as the default for folders and drives and takes over Win+E / This PC, all under
`HKCU\Software\Classes` (nothing machine-wide). Special places like Recycle Bin and Control Panel still open in Explorer.

To undo: "…" menu > "Restore Explorer as default", or uninstall Frost. Both remove only Frost's own entries and put back
whatever another app (e.g. Files) had set before.

## Linux
Download `Frost-Linux-0.4.4-x64.tar.gz` from the [latest release](https://github.com/GhostfazeRel/frost/releases/latest), then:

    tar -xzf Frost-Linux-0.4.4-x64.tar.gz
    cd Frost-Linux-0.4.4-x64
    ./install.sh

It installs just for you (no root, no .NET needed) into `~/.local/share/frost`, adds Frost to your app launcher and a
`frost` command in `~/.local/bin`. The installer asks **"Make Frost your default file manager?"**; skip the question with
`./install.sh --default` or `./install.sh --no-default`. If you say no, your current file manager stays the default.
You can switch later from the "⋯" menu: "Make Frost the default file manager" / "Restore previous default file manager".
Setting the default uses `xdg-mime` (folders, `inode/directory`), so it works in any desktop that follows the
freedesktop standard (GNOME, KDE, Hyprland, niri, Sway, …).

Works with other apps: copy/cut in Frost and paste in Nautilus, Dolphin, Thunar and others (or the other way round),
and drag files between Frost and other apps in both directions. Inside Frost, drag onto a folder, empty space or a sidebar
place: Shift moves, Ctrl copies, otherwise it moves on the same drive and copies across drives. Files dragged in from an
app that only offers a copy are always copied, so the original stays where it was.

Needs: x64 Linux with X11 or XWayland, `gio` (glib2) for the trash, `xdg-utils`. Settings are in `~/.config/frost`.
Delete moves to the trash; where a drive has no trash (e.g. `/tmp`), Frost refuses and Shift+Delete deletes permanently.

Uninstall: `~/.local/share/frost/uninstall.sh` (puts your previous default file manager back; keeps your settings).

## Windows updates
The installed Frost checks [GitHub releases](https://github.com/GhostfazeRel/frost/releases) at most once a day, in the background.
When a newer version is out it asks first: "Download and install", "Skip this version" or "Later". Downloads come only over HTTPS from
github.com. Frost requires a valid SHA-256 digest from GitHub before offering an update and verifies the download against it before launching setup.
Frost then closes, updates itself with your current options and reopens. If that fails, the setup window opens so you can try again. Check by hand anytime: "…" menu > "Check for updates"
(the only way for copies run without installing).

## Build

Use the .NET 10 SDK or newer with the .NET 10 runtime for tests.

    dotnet build Frost.slnx
    dotnet test Frost.slnx
    dotnet publish src/Frost.App -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o dist

Linux: `dotnet test tests/Frost.Linux.Tests` (runs headless) and `packaging/linux/build.sh`, which writes
`dist/Frost-Linux-<version>-x64.tar.gz`. Run from source: `dotnet run --project src/Frost.Linux`.

The Windows release asset is that same `dist/Frost.exe` renamed to `Frost-Setup-0.4.4.exe` (a file name containing "setup", or the `--install` argument, starts the installer).

## Layout
- `src/Frost.Core` – listing, sorting, search, copy/move/delete (cross-platform, unit tested)
- `src/Frost.Shell` – Win32 interop: icons, thumbnails, native context menu, recycle bin, clipboard, acrylic
- `src/Frost.App` – WPF UI (Windows)
- `src/Frost.Linux` – Avalonia 12 UI and Linux integration (trash via gio, xdg-open, xdg-mime)
- `packaging/linux` – Linux installer, uninstaller and release build script

## Shortcuts
Ctrl+T/W new/close tab · Ctrl+Shift+T reopen tab · Ctrl+Tab next tab · Alt+Left/Right back/forward · Alt+Up parent ·
Ctrl+L / F4 address bar · Ctrl+F / Ctrl+E search · F2 rename · Ctrl+Shift+N new folder · Ctrl+C/X/V · Del recycle ·
Shift+Del delete permanently · Alt+P preview pane · Ctrl+wheel icon size · F5 refresh ·
Ctrl+Z undo · Ctrl+Y / Ctrl+Shift+Z redo · Ctrl+Shift+P command palette · Ctrl+P go to folder (Ctrl+Enter: new tab) · F2 on several items: batch rename ·
Space Quick Look · Ctrl+\\ split view · F6 switch side · F5 copy to other side (while split)
