# Frost 0.4.2

## Windows and Linux

- Right-click a file and choose **Checksums** to calculate SHA-256, SHA-1 and MD5. Copy SHA-256 or paste a checksum to compare it with the file. Frost ignores spaces, colons and letter case.
- Choose **Clean up empty folders** to review empty folder trees before sending them to Trash or the Recycle Bin. Frost lists only the top folder of each empty tree. Files, folder links and inaccessible content protect their parent folders.
- Frost checks the active tab and path and rescans after confirmation. If a proposed folder no longer qualifies, the entire operation stops. Filesystem changes are still possible between the final scan and the move.

## Windows updates

Frost requires a valid SHA-256 digest from GitHub before offering an installer. It checks the download against that digest before running setup.

This release also updates Avalonia to 12.2.0 and refreshes the test dependencies.
