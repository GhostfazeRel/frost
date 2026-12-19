# Frost 0.4.2 release candidate verification

Upgrade baseline v0.4.1. No transparency branch changes included.

## Local checks

- All 208 core and 30 Linux tests passed on .NET 10.0.14. The working tree passed `git diff --check`.
- The Release solution build succeeded with .NET SDK 11.0.101 and zero warnings or errors. Tests used a temporary .NET 10.0.14 runtime assembled from the cached Linux runtime package. An earlier .NET 11.0.1 roll-forward run failed the freedesktop thumbnail cache test.
- README 37–38 and 41 have partial automated coverage for known hashes of `abc`, matching and mismatching comparisons, nested folders, inaccessible content and a folder gaining a file between scans.
- README 42 passed a Linux smoke test in an isolated home. Installed with `--no-default`, checked the desktop entry, launched the installed command and confirmed it stayed running for four seconds. Stopped the process and verified uninstall removed the command, desktop entry and application directory.
- Windows x64 cross-publish and Linux x64 packaging succeeded. Local SHA-256 values follow.

```text
d22f7d949478547fa7f789a01e8f3db7ba656e92bca0d55b92a93e8692725c21  Frost-Linux-0.4.2-x64.tar.gz
3e489806da00afb7b81c50eb5b1d04d90ed68b1f7c348eae4b62eee6131c6ad9  Frost-Setup-0.4.2.exe
```

## Pending before publication

- Windows 11 fresh install and upgrade from 0.4.1, startup, shortcuts and settings retention.
- Both packaged clients need interactive checks of displayed hashes, clipboard, comparisons, cleanup eligibility, navigation cancellation, changes during confirmation and trash contents.
- Obtain publication authorization after package checks pass. After publishing, compare both GitHub asset digests with local values and verify the live updater from 0.4.1 on Windows before announcing.
