# Previous releases

## 0.4.4
Updates that install by themselves, readable names in the tool windows, and no files showing through "What's using space?". See the [release notes](release-0.4.4.md).

## 0.4.3
Glass that stays see-through when Frost loses focus, and no more doubled window buttons. See the [release notes](release-0.4.3.md).

## 0.4.2
Checksums, "Clean up empty folders" and verified Windows updates. See the [release notes](release-0.4.2.md) and [verification results](verification-0.4.2.md).

## What's new in 0.4.0 (Windows and Linux)
- **Picture preview on click.** Click a picture once and a large, correctly rotated preview opens on the right with its details: format, size in pixels and megapixels, dates, and for photos the date taken, camera, lens, exposure, focal length and location (with a Copy button and a "📍 has location" badge), plus the picture's five main colours (click one to copy its hex code). Other files close the pane again unless you pin it with Alt+P. The pane width is resizable and remembered; "Preview pictures on click" in the … menu turns auto-open off.
- **Quick Look.** Press Space on any file for a floating preview: pictures with zoom and pan, text and code, ZIP contents, folders. Left/Right flip through the folder, Enter opens, Space or Esc closes.
- **Photo tools** (right-click one or more pictures): Rotate left/right and Remove location (JPEG, lossless: only the metadata changes), Convert to PNG/JPG (and WebP on Linux), Resize (50%, 1920 px, 1280 px, custom). Conversions write new files next to the originals. Everything is undoable with Ctrl+Z.
- **What's using space?** Bars showing what takes up space in the current folder, with drill-in.
- **Find biggest files.** Scans every drive at once and shows the top 50 files on each, plus a combined list, live.
- **Split view** (Ctrl+\\): two folders side by side. F6 switches side, F5 copies to the other side.
- **Find duplicate files.** Groups identical files, with Keep newest/oldest, moved to the Recycle Bin/trash (undoable).
- **Linux:** picture thumbnails in Large and Extra large views, shared with other apps through `~/.cache/thumbnails`.

Known limits: Remove location clears the EXIF GPS data, not XMP location tags some editors add. HEIC/AVIF pictures show info but no preview without a codec. On Windows, converted/resized copies don't keep camera data and the split view's right side has no tabs (same on Linux).

## What's new in 0.3.0
- **Undo / Redo.** Ctrl+Z undoes your last rename, new folder/file, copy, move or batch rename; Ctrl+Y (or Ctrl+Shift+Z) redoes it. Frost checks that everything is still where it should be and refuses rather than overwrite anything. Deleted files go to the Recycle Bin: Ctrl+Z offers to open it so you can restore them from there. The last 50 actions are remembered.
- **ZIP archives.** Right-click any selection and choose "Compress to ZIP"; right-click a .zip for "Extract here" or "Extract to…". Runs in the operations panel with cancel, never overwrites (new names like "Photos (2).zip"), and refuses archives with unsafe paths. The preview pane lists a zip's contents.
- **Batch rename.** Select several items and press F2 (or right-click, Rename…) to rename them all at once: find and replace (plain or regex), prefix, suffix, numbering with `{n}` (start, step, digits), and lower/UPPER/Title case, with a live preview. Conflicts and invalid names are marked in red and block the rename; the operation is all-or-nothing (rolled back on failure), and swaps like a->b, b->a work. One Ctrl+Z undoes the whole batch.
- **Command palette and Go to folder.** Ctrl+Shift+P searches every Frost command by typing a few letters, with its shortcut shown. Ctrl+P jumps to any recent, pinned, drive or nearby folder, or paste a full path; Enter opens it here, Ctrl+Enter in a new tab.
