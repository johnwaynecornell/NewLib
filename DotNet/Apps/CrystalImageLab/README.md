# CrystalImageLab — Ion

CrystalImageLab is NewLib's first image-processing application built on a
Crystal panel. It uses FEisel / rgba_f as the only authoritative working image.
The initial foundation opens, presents and exports one image; transform editing
and document tabs are intentionally not part of this milestone.

## Build and run

Enter a configured NewAge workspace with JWCEssentials, CrystalCatalystLibrary
and NewLib registered. Build native dependencies as usual, then managed
dependencies in that order. For an already built workspace:

```bash
newage_build_managed.sh NewLib Debug
CrystalImageLab
CrystalImageLab "/path/to/a picture.png"
newage_test.sh managed NewLib Debug --select managed:CrystalImageLab.Tests
```

The application solution lives here and is built after the existing NewLib
library solutions. The launcher is generated using NewAge_forward.sh; native
discovery follows the entered workspace's lane. The csproj is a consumer of
staged references, not an offering. Its references correspond to
`newage_csproj apply CrystalImageLab/CrystalImageLab.csproj NewLib_Crystal --recursive --dry-run`
(run from this directory). No app manifest is necessary.

## Linux and Windows smoke procedure

Use the normal NewAge shell (Git Bash on Windows). Try both landscape and
portrait images, JPEG and a PNG with translucent colored pixels.

1. Run `CrystalImageLab --help`, then launch with no arguments. Check the dark
   Ion palette and neutral viewport. Resize to wide, tall and very small
   windows; re-expand. No image, controls or status should cause a crash.
2. Type or paste a full input path into the first field (spaces and Unicode
   recommended). Click **Open** or press Enter in the field. Check dimensions,
   rgba:float32 and straight-alpha information, correct colors and aspect.
   Transparent parts should blend with the neutral grey viewport, not darken
   the source twice. Try opening a different image, then a nonexistent path;
   the previous image must remain visible after failure.
3. Resize and maximize repeatedly while viewing an image. Verify that
   aspect ratio is unchanged, the image remains centered, and borders/content
   do not flicker excessively. Tab/click between fields and buttons; verify
   clipboard paste, hover and keyboard focus.
4. Output path defaults to a neighboring `-export.png` file. Change it to a
   writable destination, choose **Save PNG**, then open that PNG. The export is
   8-bit RGBA, not a serialized float buffer. Existing destination paths are
   refused, including the source path. Try saving again to the same path:
   the application should report that the destination exists, leave the
   existing file unchanged, and allow saving to a new path. Test invalid
   extension/unwritable path and verify failure does not lose the working image.
5. Open and close a few times; verify prompt application shutdown, no remaining
   process, and no locked input or output files. Launch with an image argument
   from an unrelated working directory as well.

The first version uses path text fields rather than a platform-specific file
picker. Operations are synchronous; large files may briefly block interaction.
Only PNG export is implemented; image orientation/animation, profile editing and
lossless high-bit-depth import/export are future work. The UI uses existing
CrystalPanelWindow, CrystalLayoutHost, CrystalButton and CrystalTextEditor;
appearance is localized in Ion.cs. The first application does not introduce
custom frames, animated cursors, new generalized controls or a theming system.

See the [image processing inventory](../../../docs/CrystalImageLab-Inventory.md)
for the reuse audit and known legacy filter semantics.
