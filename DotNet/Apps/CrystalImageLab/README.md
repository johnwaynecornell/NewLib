# CrystalImageLab — Ion

CrystalImageLab is NewLib's first image-processing application built on a
Crystal panel. It uses FEisel / rgba_f as the only authoritative working image.
Each open image has an independent document and working image. The promoted
CrystalTabs control presents one document at a time. The operation inspector
creates independent floating-point results without editing their source. See
[CrystalTabs architecture](CrystalTabs.md) and [described parameters and reusable editor integration](DescribedParameters.md).
[Semantic JSON and artistic interchange](SemanticJson.md) — palette browser, files, clipboard and complete operation presets.
CrystalTabs, CrystalSlider and CrystalLockGlyph are provided by CrystalSkia.net;
Parameter<T> and its metadata come from JWCEssentials.net.Binding.

## Build and run

Enter a configured NewAge workspace with JWCEssentials, CrystalCatalystLibrary
and NewLib registered. Build native dependencies as usual, then managed
dependencies in that order. CrystalImageLab requires matching native and managed
CrystalCatalystLibrary builds with panel close negotiation support (now on main).
Build in dependency order:

```bash
newage_build_native.sh JWCEssentials Debug
newage_build_managed.sh JWCEssentials Debug
newage_build_coordinated.sh CrystalCatalystLibrary Debug
newage_build_managed.sh NewLib Debug
CrystalImageLab
CrystalImageLab "/path/to/a picture.png"
CrystalImageLab --workers 4 "/path/to/a picture.png"
newage_test.sh managed NewLib Debug --select managed:CrystalImageLab.Tests
```

The application solution lives here and is built after the existing NewLib
library solutions. The launcher is generated using NewAge_forward.sh; native
discovery follows the entered workspace's lane. The csproj is a consumer of
staged references, not an offering. Its references correspond to
`newage_csproj apply CrystalImageLab/CrystalImageLab.csproj NewLib_Crystal --recursive --dry-run`
(run from this directory). No app manifest is necessary.

## Imported image orientation

Import reads `SKCodec.EncodedOrigin` (EXIF orientation where supported by the
codec). All eight orientations, including reflections and transpositions, are
normalized into the working FEisel. Orientations 5–8 exchange width and height.
Pixel rearrangement copies the already-decoded straight-alpha float samples
exactly; it does not resample, blend, clamp or quantize them. Unoriented images
use the original decoded buffer. Dimensions, display, subsequent operations and
PNG export all use the normalized raster; export does not reapply or retain the
original orientation metadata. Codec and export precision limits still apply.

## Operations

| Operation | Parameter | Policy |
| --- | --- | --- |
| Invert | None | RGB = 1 − RGB; alpha unchanged; Fill avoids legacy blend. |
| Grayscale | None | Existing RGB magnitude / √3; alpha unchanged. |
| Smooth | Radius, 0–16 px | Existing clipped box average of straight RGBA. |
| Sobel | Combined, Horizontal, Vertical | Existing signed directional gradients or magnitude; alpha set to 1. |
| Weighted | Center weight, 1–32 | Normalized positive 3×3 kernel; neighboring weights 1, clipped edges, all channels. |
| Interpolate | Second document, amount 0–1 | Existing straight-channel RGBA interpolation, equal dimensions required. |
| CrossWave | Amplitude, period, phase per axis, boundary and interpolation | Direct destination-to-source sinusoidal sampling; independent result, same dimensions. |

Select an operation, edit its parameter (if any), select Defaults to reset
or Apply to create a new tab. Numeric input uses decimal point/invariant
culture. Click the Sobel choice button to cycle directions. Invalid drafts
are displayed in amber and prevent application. Each operation retains its
own draft/configuration across switching. Smooth has a range-aware minus/plus
stepper with direct numerical entry; the same semantic Parameter<int>
can use another editor. For Interpolate, select the second image tab, choose
Interpolate, click **Use active tab**, then switch to the desired source
tab. The second image title appears in the parameter label. Equal dimensions
and distinct documents are required. Edit Amount, where 0 is the source and
1 is the second image. Closing a captured second tab clears the inspector
selection but never changes an already captured execution. Direction names follow NewLib
method names (Horizontal responds to horizontal edges). Signed RGB is not
clamped; the on-screen display and PNG export have limited range.

Generated documents have no original path, a descriptive title and a
suggested sibling export filename; if it already exists, choose a different
path. They remain marked modified after PNG export, since PNG is not a
floating-point checkpoint. Closing a modified tab offers explicit Discard
and Keep buttons in the footer, targeted to that tab (not necessarily
the selected tab). Selection changes cancel a pending discard. Whole-window
closure negotiates through ICrystalPanel.OnCloseRequested: with modified
documents or pending work, Discard and Keep appear in the footer. Keep
preserves documents. Discard authorizes closure; if processing is active,
the app waits without blocking the UI and suppresses only the completed
result. Keep can revoke the decision while waiting; once completion is
consumed and a close is posted, the decision is final. Repeated requests
do not recursively close. Forced Dispose joins the worker synchronously.

## CrossWave

Select CrossWave to see the parameter inspector and live cyan/violet sampling
grid. Amplitude X/Y defaults to .05 (relative width/height), period X/Y to 1
(relative driving height/width), and phase X/Y to 0 turns. Amplitude permits
−1 to 1; period .05 to 10; phase −1 to 1. Values must be finite. Negative
amplitude reverses displacement. Click the choice buttons to cycle
Wrap / Clamp / Mirror / Transparent and Bilinear / Nearest. Wrap and
Bilinear are the defaults. Fractional sampling is alpha-weighted, returned
as straight RGBA, with no working-channel clamp.

Amplitude and period each start **linked**. Click the Ion closed padlock to
show independent X/Y fields; click the open padlock to relink from X.
Linked values are written to both real parameters; phase is independently
editable. Defaults restores values while keeping your linking preferences.
Invalid drafts keep the most recent valid configuration and disable Apply.
Toggle a link to discard both affected drafts and use committed values.

The grid illustrates mapped **destination sample locations in source
coordinates** (gray rectangle = original source extent); it is not a
rendered image or the inverse of a forward warp. Cyan lines trace horizontal
destination grid lines; violet traces vertical lines. The preview preserves
the selected document aspect, updates as valid numbers change, and uses
the same NewLib `CrossWave` mapping as the worker. It remains on the UI
thread and is withdrawn when switching operations. Very small windows may
need expansion for comfortable editing.

See [spatial sampling contracts](../../../docs/SpatialSampling.md) and
[linked editor and preview design](DescribedParameters.md#linked-presentations-and-previews).

## Processing and Ion Orbit

Execution uses one long-lived dedicated processing thread. Capture occurs
on the UI thread, which retains source document and secondary image identity
through the queued execution. Only one request can be outstanding (including
an unconsumed completion). AfterIdle consumes results or failures on the
window thread. The original source is read-only; closing either source tab
while computing is allowed, and the captured request owns the references
until completion. New results are selected regardless of intermediate tab
selection. Parameter editing and window movement/resizing remain available.
Open and Apply are disabled during a whole-window confirmation.

By default computations are serial; `--workers N` (1–64, 1 is serial)
initializes a Lightning batch on the processing thread, not the window
thread. Existing Fill-based transformations, Smooth, weighted and blend
operations slice independent rows; the Sobel convolution remains serial.
No percentage or cancel claim is made. Current Lightning worker delegates
must not throw (the infrastructure does not marshal worker exceptions);
regular processing-thread exceptions are returned to the UI. The batch
and worker are joined at shutdown. No general speedup is promised.

Ion Orbit is a 33×33 cyan/violet animated cursor with a fixed central hotspot,
a reused pixel buffer and 24 Hz tick cadence. It is the root fallback while
busy, so interactive controls retain their normal hand/text cursors.
Crystal's activation/deactivation handles exit, reentry and shutdown.
A persistent PROCESSING status remains in the title area regardless of pointer
position or tab switching.

## Linux and Windows smoke procedure

CrossWave-specific smoke (also run with `--workers 4`):

1. Open a non-square image with distinct edges or a translucent PNG.
   Select CrossWave, verify linked amplitude/period lock glyphs and the live
   grid. Set amplitude to 0: Apply must produce an independent identity tab.
2. Unlock amplitude, edit X and Y independently, then relock: Y follows X.
   Repeat with period. Try a negative amplitude and phase .25; enter period
   0 or nonnumeric text and verify validation and unchanged preview, then reset.
3. Cycle the four boundaries and both interpolation choices; use a strong
   amplitude on an image with prominent edges. Wrap crosses the seam,
   Transparent introduces clear regions without darkening the RGB at edges.
4. Resize from wide to narrow and back; switch operations, return to CrossWave,
   and verify grid and editor state. Start a large transform, then edit
   parameters and switch tabs while Ion Orbit is active. The result must use
   the captured parameters; export it and reopen the PNG. Test whole-window
   Keep and Discard while processing, then confirm clean shutdown.

Use the normal NewAge shell (Git Bash on Windows). Try both landscape and
portrait images, JPEG and a PNG with translucent colored pixels.

For orientation specifically, on Linux and Windows:

- Open an asymmetric non-square JPEG or WebP with EXIF orientation 6 or 8
  (such as a portrait phone photo) and compare to an orientation-aware viewer.
  Check that dimensions are exchanged from the encoded raster.
- Open a mirrored example (orientation 2, 4, 5 or 7); compare distinct corners
  or readable text, not just the aspect ratio. Try a translucent WebP if available.
- Apply Invert or Smooth with radius 0; the generated tab retains the normalized
  dimensions and geometry. Export to a new PNG, reopen it and verify that no
  second rotation or reflection occurs. Check translucent colors and file closure.
- The automated `OrientationTests` use all eight variants of a lossless 3×2
  RGBA WebP, a rotated JPEG, and exact unrestricted float sample rearrangement.


1. Run `CrystalImageLab --help`, then launch with no arguments. Check the dark
   Ion palette and neutral viewport. Resize to wide, tall and very small
   windows; re-expand. No image, controls or status should cause a crash.
2. Type or paste a full input path into the first field (spaces and Unicode
   recommended). Click **Open** or press Enter in the field. Check dimensions,
   rgba:float32 and straight-alpha information, correct colors and aspect.
   Transparent parts should blend with the neutral grey viewport, not darken
   the source twice. Open several different images (including the same file twice). Each should
   have a separate tab and the newly opened image should be selected. Try a
   nonexistent path; all existing documents and selection must remain unchanged.
3. Resize and maximize repeatedly while viewing an image. Verify that
   aspect ratio is unchanged, the image remains centered, and borders/content
   do not flicker excessively. Tab/click between fields and buttons; verify
   clipboard paste, hover and keyboard focus.
4. Switch by clicking a title and using Ctrl+Tab / Ctrl+Shift+Tab. Open
   enough images to overflow the tab strip, scroll horizontally, and verify
   the selected tab is revealed on switching. Resize narrow then wide again.
   Click the × on an unselected tab: only that document should close, without
   selecting it. Close the selected tab: the next neighbor (or preceding tab
   at the end) should become selected. Ctrl+W closes the selected document.
5. Output path defaults to a neighboring `-export.png` file. Change it to a
   writable destination, choose **Save PNG**, then open that PNG. The export is
   8-bit RGBA, not a serialized float buffer. Existing destination paths are
   refused, including the source path. Try saving again to the same path:
   the application should report that the destination exists, leave the
   existing file unchanged, and allow saving to a new path. Test invalid
   extension/unwritable path and verify failure does not lose the working image.
6. Select Invert and Apply. Check a new tab, source unchanged, transparency
   preserved. Select Smooth, enter -1 or 17, check amber validation and
   disabled Apply; restore Defaults, then enter 0 and Apply for an independent
   identity result. Try radius 3, Grayscale, each Sobel direction (opaque),
   and Weighted with center weights 1 and 8. Apply a filter to a generated
   document, switch to its source, verify unchanged image and independent
   output paths. Try export twice, verify no overwrite.
7. Close an unselected generated tab. Verify the selected tab does not
   change, Keep leaves the result available, and Discard removes only the
   named result. Try closing a selected result with Ctrl+W, then discard.
   Resize narrow and wide with each editor and while discard is pending.
8. Capture a second image with **Use active tab**, switch to the source,
   test Amount 0, .5 and 1; try identical or differently sized documents.
   While a larger operation runs, resize, switch tabs/edit parameters,
   close the source or second tab, and verify the result retains the
   captured input and parameter values. Check Orbit over the neutral/image
   area and normal control cursors, leave/reenter, and note persistent status.
9. Close the window with generated results: Keep must preserve them;
   Discard must close. Repeat during an expensive operation, Keep during
   waiting to accept the result, or Discard and wait for clean shutdown.
   Test repeated window-manager close requests and a clean/no-document close.
10. Close all tabs, verify the empty viewport and disabled Save PNG, then
   reopen an image. Open and close a few times; verify prompt application shutdown, no remaining
   process, and no locked input or output files. Launch with an image argument
   from an unrelated working directory as well. Repeat operations with
   `--workers 4` and confirm identical outputs and prompt process shutdown.

The application uses path text fields rather than a platform-specific file
picker. Image import/export are synchronous; large files may briefly block interaction.
Only PNG export is implemented; image animation, profile editing and
lossless high-bit-depth import/export are future work. The UI uses existing
CrystalPanelWindow, CrystalLayoutHost, CrystalButton and CrystalTextEditor;
appearance is localized in Ion.cs. This milestone does not introduce
custom frames, generalized controls or a theming system; Ion Orbit is the
application's initial animated cursor.

See the [image processing inventory](../../../docs/CrystalImageLab-Inventory.md)
for the reuse audit and known legacy filter semantics.

## Resize and composite color editing

Select **Resize** for a new independent image with a specified canvas size.
The cyan aspect padlock keeps width and height proportional to the selected
source, while unlocked dimensions edit independently. Either dimension can
lead; relinking retains width. Percentage shortcuts (25/50/100/200%) always
refer to the current source. Defaults restore source dimensions. Switching
sources retains width and recomputes height if linked, otherwise keeps both.

Stretch scales to the canvas; Fit contains and pads (odd extra pixels on
right/bottom); Fill crops the central source region. DDA nearest uses legacy
edge alignment with direct replacement; Nearest uses pixel centers; Bilinear
is smooth alpha-weighted sampling; Area integrates fractional pixel coverage
and is particularly useful before Sobel when reducing. Area also supports
mixed axes and box-based enlargement. See [SpatialSampling](../../../docs/SpatialSampling.md).

Fit's border defaults to transparent black. The RGBA fields accept arbitrary
finite floats. A bounded slider displays each channel (grey track when outside
[0,1]); only a user gesture changes the value to the slider's range. The swatch
displays a checkerboard through alpha. RGB padlock links R/G/B with R leading;
A is always independent. Named colors opens a scrollable palette backed by
HtmlColors; choose a row or use arrows and Space/Enter; Escape/outside click
dismisses. Named presets include alpha = 1; a non-grey preset withdraws RGB
linking. The geometric preview uses the same placement as execution and
illustrates aspect distortion, border and crop without computing image pixels.
Fit borders replace uncovered pixels only (no blending into translucent content).

Resize canvas limits: 32768 per axis, 32 Mi pixels (512 MiB output storage).
Allocation failures are reported by the processing worker. Actual available
RAM and existing documents still matter. The output document remains float
straight RGBA, independently exportable under the existing overwrite policy.

On wide windows the operation inspector is compact: Resize presents dimensions
and shortcuts, the RGBA editor, and the preview side by side; CrossWave groups
amplitude/period, phase/sampling and its preview. The inspector requests only the
height of those rows and caps its content width on larger displays, leaving more
space for the image. Narrow windows retain the stacked presentation.

### Resize Wayland/Windows interactive smoke

- Build with the normal NewAge managed build. Pure managed numerical tests
  need not be repeated on both platforms solely for the math; run interactive
  window, pointer, keyboard, popup scrolling, cursor and closure checks there.
- Open a landscape or portrait with distinct colored edges. Resize Defaults
  should reflect its dimensions; try 25%, 50%, 100%, 200%, edit each dimension
  with aspect linked, unlock and edit independently, relink and switch source.
- Select Stretch, Fit and Fill; compare the geometric circle/grid, crop outline,
  and actual output. Try a translucent colored border for Fit and export/reopen.
- Edit R/G/B/A independently, use RGB padlock, type an extended value such as
  1.5 or -0.3 and verify grey slider without clamping the text. Move the slider
  intentionally, try keyboard arrows, invalid text and Defaults. Browse the
  named palette using mouse, wheel and keyboard; choose a colored preset,
  reopen and Escape/outside-click. Verify no underlying control activates.
- Resize window wide/narrow and restore. Run Area reduction on a large image,
  then Sobel on the small result. While processing, edit parameters or switch
  tabs; the result must use its original snapshot. Verify busy cursor,
  independent source/result, protected export and Keep/Discard on close.

## Artistic typography

The **Path Art** operation (formerly Typeset) creates an editable low-resolution preview over
the source and generates an independent floating-point document on Apply.
It uses Skia font outlines, PathAdapter distance fields and arbitrary-domain
palettes for contour, interior and exterior artistic treatments. SVG is now a
sibling source with graphical specimens, file import, markup editing and
silhouette/centerline interpretation. Treatment scale is independent of
geometry size. Prepared fill classifies the original curves while reducing
native containment queries, independently of geometric detail. See
[Path Art](PathArt.md). Wide windows
place the three-page inspector beside the image; drag to position the artwork.
Use Geometric detail in Typography to trade curve fidelity for fewer edges,
with completed field counts and timing shown alongside the numeric editor.
See [the typography guide](Typography.md) for controls, field caching, limits,
headless specimens and the Wayland/Windows smoke checklist.

## Contextual interaction

Right-click in path, typography, SVG markup or numeric text editors for
Cut/Copy/Paste/Delete selection/Select all. Menu or Shift+F10 invokes the
focused editor. Right-click retains the caret and selection even outside
the selected text. Escape, outside-click, layout changes or window focus loss
withdraw the context. Text shortcuts use the same editing capabilities. The panel supplies one
composer-owned contextual fallback for text editors, including nested JSON
file prompts; individual editors may specialize or decline the inherited menu.

Right-click the palette strip or unused palette-editor space for Browse presets,
file load/save and Copy/Paste JSON. Text fields inside the palette take priority
with the inherited text menus. The visible Palette button stays available and both
paths use the same semantic JSON actions. Clipboard discovery is only an
availability hint; pasted content still goes through validation. Right-click a
document tab for Select document or Close document; the latter follows the
existing discard confirmation. No additional document state or operation is
introduced.

Wayland/Windows smoke: select inside/outside a text selection and test Unicode
copy and paste; check that an invalid SVG/numeric draft is unchanged simply by
opening/dismissing. Test Menu/Shift+F10, arrows and Enter, Escape and outside
dismissal, edge placement, resize, repeated invocation, and shutdown. Copy an
authored palette via context, change it, paste and confirm exact restoration;
paste incompatible JSON and confirm no partial mutation or Apply. Use the
visible Palette browser as before. Try selecting and closing a different
document via its header, including cancel/confirm discard for unsaved artwork.
Switch document or close the app while a context is open.

### File browsing

Use **Browse** next to the Open and Save PNG path fields, on the SVG page, or in
a palette/operation preset JSON file dialog. The embedded CrystalFilePicker
uses accepted directory navigation, a hideable lazy directory tree, contents,
history, editable paths and filenames. The direct path workflow remains
available. Browse selection feeds the same image/SVG/JSON import and export
functions; selection alone does not create a file. Save browsing refuses an
existing destination, and the execution-time protected write remains in place.
PNG and JSON save browsing supply a default extension where none is entered.
SVG browsing filters SVG files; JSON browsing filters JSON files. Image Browse filters common image extensions; direct path entry still
allows the existing decoder to validate any filename. Dismiss with Cancel
or Escape; changing documents or closing ImageLab withdraws the picker.
For smoke, exercise each Browse button, cancel, navigate to a missing location,
restore the hidden tree, then select both an eligible and ineligible file and
verify that existing PNG/JSON destinations remain protected.

### Import multiple images

The image Browse action opens a multiple-file picker with common image
extensions. Inspect rows separately from checked choices; checkbox, Space,
Select all, Clear choices and filename-entry toggling are supported. Ctrl-click
toggles a row, Shift-click chooses an inclusive range, and Ctrl+Shift-click
adds a range to the existing choices.
Acceptance imports in contents display order, one independent background
decode at a time, using the existing orientation-normalized floating-point
image acquisition. Successful decodes become independent document tabs;
failures are reported by filename and do not discard successful imports or
existing documents. The Browse action becomes Cancel during decoding;
it discards uncompleted work (an in-flight codec call is allowed to finish).
Closing likewise prevents publication of pending imports. The direct image
path workflow remains single-file. PNG export, SVG and semantic JSON
browsing remain single-selection, with existing overwrite and validation
policies.

Smoke on Wayland and Windows: choose several image files plus an invalid
image with a supported extension, accept, and check order, dimensions,
retained existing tabs and error feedback. Cancel a subsequent import and
close during pending decoding. Verify single PNG export and JSON/SVG import
still follow their established validation.
