# Boundary-aware spatial sampling and CrossWave

The public NewLib types are in namespace `NewLib` (source: `Spatial/`).
These are opt-in additions; FEisel.InterpolPoint, Fill, Clear and the legacy
filter contracts have not changed.

## Coordinates and boundary policies

`SpatialSampling.Sample(image, x, y, boundary, interpolation)` takes double
pixel-center coordinates. Integer (0,0) is the center of the top-left pixel;
x increases to the right and y down. Nearest uses floor(coordinate + 0.5)
(ties toward the positive axis). Bilinear uses floor, rather than truncation,
with weights (1-fx)(1-fy), fx(1-fy), (1-fx)fy, fx fy. Each contributing
integer index is resolved independently on both axes.

For an axis with N samples (0 through N-1):

| Boundary | Integer index resolution | Example for N=3, indices -3 … 5 |
| --- | --- | --- |
| Wrap | Positive modulo N | 0 1 2 0 1 2 0 1 2 |
| Clamp | Saturate index to [0,N-1] | 0 0 0 0 1 2 2 2 2 |
| Mirror | Reflect about the centers of the endpoint pixels, period 2(N-1), no duplicated endpoints | 1 2 1 0 1 2 1 0 1 |
| Transparent | Out-of-range index contributes RGBA (0,0,0,0) | – – – 0 1 2 – – – |

Wrap therefore interpolates the last and first pixel at the seam (e.g.
x=2.5 on a three-wide raster), and mirror reverses direction at the last
pixel center. Wrap, Clamp and Mirror resolve singleton axes to the only
pixel; Transparent still includes outside samples. Far outside the
transparent support, sampling returns transparent black. Huge finite
coordinates are reduced before integer conversion. Nonfinite coordinates,
invalid enum values and empty/mismatched storage are rejected.

## Alpha and numeric contract

Nearest and exact integer bilinear samples return the original RGBA struct.
For fractional bilinear sampling, compute A = sum(w_i * a_i), and RGB =
sum(w_i * a_i * rgb_i) / A. Returned pixels are straight alpha, not
premultiplied. Transparent black therefore reduces coverage without
accidentally darkening a visible RGB sample. Zero-weight samples are omitted;
zero-alpha contributions do not influence weighted RGB. If A is exactly
zero (all samples transparent or signed alpha cancellation), retain the
straight weighted RGB sum and return alpha zero. This fallback preserves
informational hidden RGB and avoids division by zero. Negative and >1 alpha
are not clamped; signed weighted alpha near zero can generate large RGB.
No quantization, sRGB linearization or repair of nonfinite source pixels is
performed. The older rgba_f.Interpolate is straight-channel arithmetic and
is intentionally not used for fractional alpha-weighted sampling.

## Destination-to-source transform

```csharp
var result = SpatialTransform.Apply(source, (x, y) => (x + .5, (double)y),
    SpatialBoundary.Wrap, SpatialInterpolation.Bilinear);
SpatialTransform.Apply(source, independentTarget, (x, y) => (x * 2.0, y * 2.0),
    SpatialBoundary.Clamp, SpatialInterpolation.Nearest);
```

The allocated overload preserves source dimensions. The supplied-target
overload accepts any positive target dimensions; aliased arrays are rejected
even when the FEisel wrappers differ. Coordinates are mapped independently
from sampling and results are assigned directly to target.m[y,x], without
legacy drawing alpha modes. Both use Lightning Batch.DistributeUneven to
slice disjoint output rows, or execute serially when no batch exists.
The source, target storage and mapping configuration must remain stable
throughout execution; mapping delegates must be thread-safe, nonrecursive
with respect to the active batch, and must not invoke UI. Mapping/sampling
exceptions are captured inside the slices and rethrown on the caller after
join. A throwing transform may partially populate a caller-owned target;
the allocating overload never publishes a partial result.

## CrossWave

```csharp
var wave = new CrossWave(amplitudeX: .05, amplitudeY: -.08,
    periodX: 1, periodY: .5, phaseX: .25, phaseY: 0);
var result = wave.Apply(source, SpatialBoundary.Wrap, SpatialInterpolation.Bilinear);
```

For destination normalized coordinates u,v:

```text
sourceU = u + amplitudeX * sin(Tau * (v / periodX + phaseX))
sourceV = v + amplitudeY * sin(Tau * (u / periodY + phaseY))
```

Both displacements use the **original** destination coordinates; this is a
direct sampling map, not the exact mathematical inverse of a forward warp.
Amplitude is relative to the displaced dimension, period relative to the
driving dimension, phase expressed in turns. The immutable constructor
requires finite parameters and strictly positive periods. Negative amplitude
is allowed. Sine arguments are reduced periodically before evaluation.

Destination pixel centers are u=(x+.5)/width and v=(y+.5)/height. Apply
converts the displacement back to pixel units and adds it to the integer
center directly, giving exact zero-amplitude identity without the floating
round-trip through normalized coordinates. Apply precomputes the horizontal
offset for every row and vertical offset for every column: O(width+height)
sine evaluations and temporary doubles instead of two sine calls per pixel.
Sampling/writing is O(width*height). Allocated output has the same dimensions,
and the source never changes. The mathematical mapping used by preview
is MapNormalized, sharing the same displacement functions as Apply.

## Resize: pixel-edge geometry and resampling

`ImageResize.Apply(source, width, height, placement, method, border)` allocates an
independent FEisel. `ResizeGeometry` is the immutable placement calculation shared
with the application preview. Geometry uses pixel **edges** (source pixels occupy
[0,1), [1,2), ...); `SourceCenter(x,y)` maps a content-local destination center
back into SpatialSampling's integer-center convention. `Coverage(x,y)` reports
the corresponding half-open source footprint in edge coordinates.

- Stretch: full source to entire canvas, independently scaled.
- Fit: scale uniformly to contain the source, round each content extent to nearest
  integer (ties away from zero, minimum one pixel), center integer content and put
  any odd padding pixel on right/bottom. Rounding introduces up to half a pixel of
  aspect approximation, except the minimum-one-pixel case. Fill only uncovered
  pixels with the supplied straight RGBA; source samples replace rather than
  composite over the border.
- Fill: continuous centered source crop, uniform scaling to the requested canvas.
  No oversized intermediate or integer source-crop approximation. DDA uses the
  lower edge of the cropped footprint. Border is ignored by Stretch/Fill.
- Unchanged dimensions produce an exact independent copy, regardless of method.

| Method | Sampling convention |
| --- | --- |
| DdaNearest | Edge-aligned floor(x × sourceWidth / destinationWidth), existing FEisel.Blt with Alpha:false for full-source Stretch/Fit; equivalent safe direct edge mapping for fractional Fill crops or unsafe legacy int products. |
| Nearest | Pixel-center floor((x + 0.5) × scale), with edge clamp. |
| Bilinear | SpatialTransform region mapping, clamp source edges, alpha-weighted straight RGBA. |
| Area | Exact overlap of each destination pixel footprint with piecewise-constant source pixels. Normalize coverage-weighted alpha; RGB is alpha-weighted and returned straight. |

FEisel.Scale also uses edge-aligned integer indexing, but its legacy Clear path
may blend translucent pixels; it is not used. Lightning.Differential is useful
for coordinated integer progression with explicit dominant axis, but iterates
inclusive endpoints (i <= I) whereas raster rectangles are half-open. Blt already
implements the appropriate DDA, including slice initialization; a second
Differential walker here would duplicate it. For example, 3→2 DDA picks source
0,1, center-nearest picks 0,2. 2→3 DDA picks 0,0,1, center-nearest picks 0,1,1.

Area uses double precision coverage and accumulation, sharing the spatial
alpha-weighted accumulator. Zero accumulated alpha falls back to the
coverage-weighted straight RGB, preserving hidden information (also for signed
alpha cancellation). Single covered samples return unchanged. A reduction
averages across the entire footprint, not a central point or a fixed blur
kernel. Enlargement is piecewise-constant box integration, **not** bilinear
reconstruction: many footprints cover just one source pixel; footprints across
a source edge mix by coverage. Mixed-axis scaling applies this same rule
independently to both axes. No range clipping. The direct footprint traversal
uses no additional full-image intermediate; very large/mixed resizes may require
more work than a separable implementation, which can be evaluated later.

Rows are independently sliced through Lightning. The library validates positive
dimensions, at most 32768 per axis and 32 Mi pixels (512 MiB float RGBA buffer).
This is an explicit allocation policy for Resize, not a new general FEisel
restriction. Available RAM may still cause allocation failure. Preview geometry
can be computed without allocation. Center coordinates are local to the content
rectangle; geometry also gives integer Left/Top offsets into the canvas.

Illustrative Debug timing, 3840×2160 → 640×360, Stretch, median of three runs
after one warmup: DDA 12.2 / 5.4 ms, center nearest 25.1 / 6.9 ms, bilinear
68.8 / 17.8 ms, area 212.8 / 55.8 ms (serial / four Lightning workers).
These are local scratch-host observations, not general performance guarantees.
