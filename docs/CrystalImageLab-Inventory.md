# NewLib image processing inventory

Source audit for CrystalImageLab foundations (December 2026). The implementation
is concentrated in `DotNet/Libs/NewLib/NewLib/Eisels`, `Pixels`, and the
`NewLib_Crystal` adapter, with scheduling in `Lightning.V1`. This is a
characterization of existing behavior, not a change to library contracts.

## Image and pixel primitives

| Entry point | Semantics and reuse |
| --- | --- |
| `Eisel`, `FEisel`, `BEisel`, `SEisel`, `DEisel` | Typed managed rectangular arrays; float RGBA is 16 bytes/pixel. The concrete arrays are indexed **[y,x]**, dimensions are width/height, contiguous rows. Constructors from arrays can borrow or clone; copy constructor / `Clone` allocate. `Resize(ref …)` replaces the instance when dimensions change, not a resampler. |
| `rgba_f` and generated `Pixels/*` | Sequential RGBA floats, conventional nominal [0,1] but unrestricted arithmetic. Channel-order variants, RGB, luminance, RGBLA, HSV and byte/ushort/float/double types. `Pixels_NewLib` maps types to format strings; Crystal `Pixels.ConvertPixelsPix` converts buffers. Generated casts to integers may truncate and do not consistently clamp: do not treat these as export range policy. |
| `rgba_f` operators, `Interpolate`, `Invert`, `Greyscale`, `SinFilter`, `Clamp` | Value operations, no allocations beyond the value. Arithmetic and interpolation include alpha; invert/sine/greyscale preserve alpha. Greyscale is RGB vector magnitude / sqrt(3), not perceptual luminance. Clamp explicitly bounds channels; NaN is not repaired. |
| `FEisel.Fill(value/op)`, `Clear(value/op)`, `Line`, `Rect`, `FloodFill` | In-place. Fill temporarily selects `AlphaMode.SRC`; Clear defaults to SRC_ALPHA, blends RGB using source alpha and sets output alpha to source alpha. This is not general Porter-Duff source-over. Drawing methods also depend on alpha mode. Delegate work should be independent per pixel. |
| `FEisel.Blt`, `Scale` | In-place destination; nearest-neighbor integer coordinates. Blt bounds checks both images, optional RGB blend retaining destination alpha. Scale calls Clear, so default SRC_ALPHA can attenuate translucent samples. Use distinct source/destination; overlapping self-blits or neighbor-reading writes are not generally safe. |
| `FEisel` arithmetic / `Invert` | Allocate a same-sized output but write using default Clear, which attenuates RGB by computed alpha on the initially zero target. Even adding zero need not preserve translucent RGB. Binary operators assume compatible dimensions and do not protect division by zero. Characterization test captures this legacy behavior. |
| `FEisel.Interpolate(other,q)`, `GreyScale`, `SinFilter`, `Clamp` | Allocate via Fill, so no extra alpha-sensitive blend. Useful for composing later operations; interpolation assumes matching sizes. |

## Spatial processing and filtering

| Entry point | Mechanics / caveats |
| --- | --- |
| `FEisel.InterpolPoint(float x,float y)` | Bilinear interpolation across four neighboring RGBA samples, with integer fast paths. No boundary policy: out-of-range fractional last-edge samples can throw; negative coordinates truncate toward zero. CrossWave needs an explicit clamp/wrap/mirror/transparent policy around this sampler. Straight-channel interpolation is not premultiplied-alpha resampling. |
| `Smooth(int radius)`, `Smooth(target,radius)` | Box average of all four channels, clipped at edges and renormalized by actual sample count. First overload allocates; second writes supplied target (must be distinct and correctly sized). Row parallelism; naive quadratic kernel cost, non-negative radii only. |
| `Smooth2(target,radius)` | Rolling row sums and per-worker buffers improve cost; assumes radius compatible with width and valid target, no broad radius/partition verification in this audit. Prefer established Smooth until characterization of edge cases and parity. |
| `Filter(FEisel kernel,bool normalize)` | Weighted per-channel accumulation with centered kernel and clipped boundary. Normalization divides by per-channel sum (no zero guard). Allocated target is written through Clear, so observe the alpha issue above. Signed/zero-sum kernels should not be normalized blindly. |
| `Filter<rgba_f>`, `FEisel.filter(filter,orientation,point)` and target overloads | Kernel array and explicit center cx/cy, transform offsets with `Mat2D_d`, truncate to integer sample positions, omit out-of-bounds samples, divide by per-channel weights (substitute 1 for zero sums). Point overload returns value, target overload writes one sample, full-target overload uses Fill. Ideal existing substrate for oriented filters; explicit source/target separation. |
| `SobelHorz`, `SobelVert`, `SobelCombine` | Allocate; serial signed 3x3 convolution and channel-wise gradient magnitude; missing samples skipped (effectively zero outside). Includes alpha gradients, even at boundary; not normalized and readily exceeds [0,1]. Visual edge output will need a chosen alpha/display policy. |

`TestNewLib/FilterWindow.cs` is a useful working demonstration: load a
FEisel, scale to 512 pixels wide, make a 9×9 weighted kernel with an off-center
origin, rotate per pixel based on its position, write another FEisel and swap
source/target. Its draw path already uses `WithBitmapView`. It is an
interactive demo, not a correctness or performance test.

## Scheduling and ownership

- `Lightning._Threading.Batch` partitions row work with `Distribute` /
  `DistributeUneven`. Its current batch is thread-local; without a batch,
  calls execute synchronously on the caller. The workers are explicitly started
  and require `Exit()`/join at shutdown. Avoid nested/concurrent ownership of
  shared batches, changing an image while workers read it, and UI callbacks
  from workers. The initial app doesn't start workers.
- `Eisel.PixelLease()` pins the underlying array for a scoped `BitLease`.
  Do not keep pointers or borrowed Skia objects after disposal or replace
  `Memory` while a lease is active. First/last pin transitions are not a full
  concurrency/ownership protocol; serialize lease acquisition/release on the
  app's window thread for now. FEisel itself is managed, not IDisposable.
- `PrepDataRgba` is a legacy separately pinned/truncated byte buffer (released
  by finalizer), not the presentation path for ImageLab.
- `PixDataEisel.WithPixDataView` and `WithBitmapView` scope the managed pin
  and native view. `SkiaPixFormatMap` maps rgba:float32 → RgbaF32 directly,
  and `PixDataSkia` uses packed stride. Explicit Unpremul is required; default
  Skia view is Premul and PixData format itself carries neither alpha mode nor
  color space. The array-only helpers in PixDataEisel use dimension order
  differently from Eisel; prefer the typed Eisel overload. Generic PixData view
  presently omits byte length while Action overload fills it. Neither is a
  general strided buffer adapter.

## Loading, presentation, and export

`PixDataEisel.LoadFromFile<T>` decodes via default SKBitmap, converts formats
through Crystal Pixels and copies to Eisel; the raw view does not normalize
premultiplication or carry color space. `SaveToFile` wraps supported formats
or converts to RGBA8, defaults to premultiplied bitmap view, and does not check
encoder success or truncate an existing longer file. These helpers remain
unchanged for existing callers.

ImageLab chooses a narrow application policy instead:

- sRGB-encoded straight-alpha `FEisel` working samples. Request sRGB from Skia
  on decode. Untagged inputs are interpreted as sRGB; no linear-light
  processing or explicit HDR/color-profile editing.
- SkCodec direct RgbaF32 PNG decode returned InvalidConversion in the focused
  experiment. Decode to 16-bit normalized RGBA, half-float or 8-bit according
  to codec support, then use Skia pixel conversion into the FEisel's borrowed
  PixData pointer. Import precision is limited by the selected codec and
  intermediate representation; there is no guarantee of lossless high-bit
  depth import. Only one decoded Skia intermediate is retained during conversion.
- `SKCodec.EncodedOrigin` exposes raster orientation when supported by the
  format/codec. `WorkingImage.NormalizeOrientation` copies decoded `rgba_f`
  values by exact integer coordinates for all eight EXIF orientations (5–8
  swap axes); identity/unknown origin returns the original FEisel. The decoded
  bitmap and pixel lease are released before rearrangement. Nonidentity cases
  temporarily allocate a second FEisel, without conversion, interpolation or
  alpha blending. Display, dimensions, operations and export consume the same
  normalized raster. The generic `PixDataEisel.LoadFromFile<T>` policy is
  unchanged.
- Synchronous CPU display borrows the straight-alpha RgbaF32 bitmap, without
  constructing a second persistent image. Final Crystal frame is 8-bit and
  thus cannot display unrestricted float range.
- PNG export explicitly creates a temporary BEisel with clamped/rounded
  channels (NaN maps to zero), uses an unpremultiplied view, checks encode
  success and publishes the destination from a sibling temporary file only
  if the output path is unused. Existing files are never overwritten.
  Working FEisel is not changed. No claim of preserving ICC metadata,
  EXIF metadata, animation, or HDR in an 8-bit PNG. Orientation is baked into
  the raster, not carried as metadata.

## Recommended follow-ups

1. Expose filters through small application-level operations, verifying
   straight-alpha behavior independently of UI. Start with Fill-based
   transforms, Smooth and signed Sobel; decide alpha policies before using
   legacy arithmetic or weighted Filter unchanged.
2. Boundary-aware sampling and CrossWave now exist as opt-in APIs; see
   [SpatialSampling](SpatialSampling.md). Legacy InterpolPoint is unchanged.
3. Establish a cancellable processing/preview ownership model only when
   expensive operations or multiple documents demand it. Measure batch
   scheduling and Smooth2 equivalence.
4. Expand import/export fidelity (profiles, actual high-bit-depth
   formats), visual range mapping, tabs and parameter editing when needed.

These gaps merit focused work, not a broad modernization. The companion
CrystalImageLab.Tests suite characterizes Fill/Clear, Sobel, sampling, smoothing,
non-square bridge layout, raw float precision/lease release, alpha rendering,
PNG export, all eight EXIF orientations on a lossless non-square RGBA WebP,
a JPEG EXIF rotation, exact float orientation rearrangement and layout negotiation.

## Operations pilot (December 2026)

The app now exposes Invert (Fill with rgba_f.Invert to avoid legacy Clear
blending), GreyScale, Smooth (radius 0–16), signed Sobel directions or
SobelCombine (restore alpha to 1 via Fill), and a normalized positive
3×3 weighted kernel with adjustable center weight via the oriented
Filter<rgba_f> target API and identity orientation. These are application
policies; the underlying library contracts have not changed. All five
allocate independent outputs and retain unrestricted RGB. Smoothing and
weighted filtering average straight RGBA, not premultiplied or linear-light
samples. Interpolation requiring a second document is deferred until document
selection is needed as a parameter type.

The app offers opt-in Lightning Batch row slicing (`--workers N`); serial
remains the default. Automated parity checks compare the five operations
on non-square floating-point samples with three workers. The batch is
owned by the window thread and joined at shutdown. Current worker exceptions
are not marshaled to the caller, and nested batches remain unsupported;
the pilot delegates only validated, independent row work. No claims about
speedup or Smooth2 equivalence are made.

Responsive operations follow-up: Interpolate uses FEisel.Interpolate with
matching dimensions and distinct source identities, straight-channel RGBA
including alpha, and independent output. The UI captures a second document
via the active-tab adapter; execution retains the reference even if a tab
is closed. Optional Lightning slices now belong to the dedicated processing
thread. UI reads and scoped pixel leases remain on the UI thread; computation
reads immutable source arrays and writes distinct output arrays. The app
does not yet support cancellation or arbitrary reference-valued parameter
deep snapshots. Weighted kernels remain fixed 3×3 with a center weight.

## Spatial transformations follow-up

NewLib now supplies SpatialSampling (nearest/bilinear with wrap, clamp,
endpoint-reflecting mirror and transparent policies), SpatialTransform
(allocated or distinct supplied target, direct assignment, Lightning row
slices), and immutable CrossWave. Bilinear spatial sampling uses alpha-weighted
RGB returned as straight alpha, unlike legacy straight-channel Interpolate;
exact integer samples preserve extended/hidden RGBA. See the detailed
[spatial contract](SpatialSampling.md) for signed/zero-alpha policy, coordinate
conventions, errors and aliasing. CrossWave precomputes row/column offsets
and shares the mapping with the application-local geometric preview.
The operation snapshots its eight independent parameters before processing;
linked amplitude/period editors do not alter the underlying representation.
No library presentation dependencies or legacy filter changes were added.

### Resize milestone

`ImageResize` and `ResizeGeometry` add reusable Stretch/Fit/Fill resampling to
NewLib's Spatial directory. FEisel.Blt is reused for edge-aligned direct DDA
copies, SpatialTransform for pixel-center sampling, and the shared spatial
straight-alpha accumulator for area coverage. Differential was reviewed:
its inclusive endpoint progression is different from half-open raster blits;
the existing DDA suffices. FEisel.Scale retains its legacy behavior unchanged.
Area includes mixed-axis scaling and box enlargement, not a fixed blur filter.
See [SpatialSampling.md](SpatialSampling.md#resize-pixel-edge-geometry-and-resampling).
The app exercises proportional dimension linkage, composite finite RGBA fields
with bounded display sliders, HtmlColors palette popup, and shared-geometry
preview; all remain experimental application-local presentation infrastructure.


## Artistic vector geometry (Skia PathAdapter milestone)

NewLib_Crystal now offers `NewLib_Skia.SkiaPathAdapter.Convert(SKPath)` for
font outlines, SVG paths and procedural shapes. Core PathAdapter expansion
handles coincident-endpoint excursions at output scale, and Compute prepares
primitive geometry once per field while retaining Lightning slicing and
directed-edge sign semantics. Native Skia fill classification is distinct
from the nearest-edge sign. A headless specimen applies Palette interpolation
and straight-alpha composition to FEisel without modifying CrystalImageLab.
See [Skia PathAdapter interoperability](../DotNet/Libs/NewLib/NewLib_Crystal/SkiaPathAdapter.md)
for usage, generated art, performance and limitations.

## Artistic typography

Core `PaletteDefinition` adds immutable ordered, arbitrary-domain stops and
independent endpoint policies over the unchanged historical Palette.
`PathAdapter.ComputeDistances` retains only directed distance on an offset
grid and conservatively skips distant consecutive primitive groups.
NewLib_Crystal publishes `CrystalPaletteEditor`; see
[palette contracts](../DotNet/Libs/NewLib/NewLib_Crystal/PaletteDefinitions.md).
The application-local [Typeset pipeline](../DotNet/Apps/CrystalImageLab/Typography.md)
uses independent Skia winding classification, local signed field caches and
straight-alpha FEisel composition on the existing worker. No native or
manifest changes are needed.


PathAdapter now supports non-destructive Resolve, Join and finite influence
Split. Typeset uses conservative rectangular local grids with global winding
classification; unbounded exterior treatments stay combined. See
[spatial normalization](PathAdapterSpatial.md) for contracts and limitations.

### Adaptive geometry detail

Typeset now uses flatness-only expansion by default, while core
`Expand(detail)` preserves the historical chord cap. Source-pixel detail
is a described parameter; preview scale adjusts effective tolerance.
The inspector reports completed preview/final edge, region, sample and
field timing information. Geometry detail invalidates expansion and
fields but not acquired outlines; palette and translation can reuse
adequate fields. See [contracts and comparisons](PathAdapterDetail.md).

### Path Art

The Typeset operation retains its stable ID and now accepts Typography or SVG.
NewLib_Crystal offers bounded SVG contour acquisition, and centerline fields
use unsigned exterior distance without Skia classification. Palette treatment
scale is independent of geometry and the original palette definition. See
[Path Art](../DotNet/Apps/CrystalImageLab/PathArt.md).
