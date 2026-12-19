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
