# Adaptive PathAdapter expansion

Core NewLib: no Skia dependency, no block layout or serialization change.

```csharp
var legacy = path.Expand(0.8);        // original behavior
var adaptive = path.Expand(0.8, null); // flatness only
var capped = path.Expand(0.8, 16);     // flatness + chord length
```

## Contract

The historical single-argument overload delegates with equal constraints.
The two-argument overload independently bounds the control hull's distance
to the **finite** chord in evaluated output coordinates, and optionally the
chord length. Both numerical constraints must be positive and finite.
Null disables the chord-length constraint, not the flatness test. An
already expanded adapter is returned unchanged after argument checks.
Existing line and circle primitives are never subdivided.

The de Casteljau algorithm and depth/per-curve segment safeguards are
unchanged. Endpoints, traversal direction and contour connectivity survive.
For finite affine geometry, each accepted control hull lies in the convex
detail-radius capsule about its chord. The Bézier lies in that convex hull.
Conversely, continuous chord-axis projection of the curve covers the
interval between its endpoints, so every chord point is within detail
of some curve point (coincident endpoints follow directly). Thus the
unsigned distance to the expanded curve set differs from the original
by at most detail in exact arithmetic. Floating arithmetic and Skia
conic-to-quadratic conversion have independent approximation errors.
This is **not** a guarantee of identical primitive indices, orientation
at a cusp or a directed-distance sign, or local primitive coordinates.
Collinear controls beyond the endpoint interval cannot be accepted by
an infinite-line test; the finite chord is essential.

Set output scale before Expand, or Resolve and then Expand. Join retains
complete curve records in evaluated space; finite Split requires expanded
geometry. These contracts remain unchanged. Changes to output scale
after expansion may require revisiting the original curves.

```csharp
PathAdapter joined = PathAdapter.Join(paths);
PathAdapter expanded = joined.Expand(.8, null);
foreach (var region in expanded.Split(10))
{
    // Derive and clip an integer destination rectangle as appropriate.
    // ComputeDistances(width, height, left, top) uses directed distances.
}
```

## Diagnostics

The overload `ComputeDistances(width,height,originX,originY,out var stats)`
returns identical distances with counts of considered/rejected consecutive
groups and actual primitive evaluations. Counters aggregate locally per
Lightning slice, then sum once per slice. No per-candidate counters or
locks in the ordinary overload. Diagnostic timings are not normal timings.
Traversal order, near-tie behavior, bounding-group size (24) and candidate
rejection arithmetic are unchanged. A group's rectangle can be larger
when adaptive chords are long; use the optional cap to explore trade-offs.

From an entered NewAge workspace:

```bash
CrystalImageLab --typography-detail 4
CrystalImageLab --typography-detail 0 --compact
dotnet run --no-build --project NewLib/DotNet/Libs/NewLib/PathArtSpecimen -- FreshDetail "DejaVu Serif" 4 --detail
```

The full stress uses a 1024×1024 image, twelve repetitions of "NewAge OB",
46px serif text, small finite aura, 0.8px detail. Compact uses 400×320
with separated A B and O Q. Five modes use identical source configuration.
Normal timings and diagnostic candidate counts are separate runs.
The compact command counts all modes; the stress command counts adaptive
modes (legacy full counters were measured in the pre-adaptive baseline).
The specimen overlays original curves, historical and adaptive chords and
segments, and renders identical distance palettes with original winding.


![Comparative geometry and artistic treatment](../DotNet/Libs/NewLib/PathArtSpecimen/artwork/detail.png)

## Measurements

Debug .NET 10, Linux scratch workspace, DejaVu Serif, four Lightning workers
for stress. Wall-clock milliseconds, one run per mode, not speed guarantees.
Timings exclude diagnostic counting. The initial pre-change baseline was
31,784 ms joined and 6,843 ms split (nearest 24,865 / 1,538 ms respectively);
the repeat below is faster, illustrating host variability. Compare modes
within the repeat rather than treating the earlier timings as a fixed rate.

| Stress configuration | Expanded | Regions | Samples | Acquire | Expand | Plan | Nearest | Fill | Paint | Total |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Legacy joined | 18,960 | 1 | 221,088 | 16.6 | 43.0 | 0.02 | 18,900 | 3,808 | 68.7 | 22,838 |
| Legacy split | 18,960 | 24 | 184,142 | 20.0 | 25.5 | 34.3 | 944 | 3,495 | 137.0 | 4,659 |
| Adaptive joined | 4,128 | 1 | 221,088 | 10.5 | 3.4 | 0.02 | 6,618 | 4,655 | 92.8 | 11,383 |
| Adaptive split | 4,128 | 24 | 184,142 | 7.3 | 1.3 | 8.3 | 392 | 3,485 | 102.4 | 3,997 |
| Adaptive cap 16 split | 4,128 | 24 | 184,142 | 8.3 | 2.0 | 6.6 | 408 | 3,507 | 155.7 | 4,091 |

Both joined and split have 7,344 original primitive records. Expanded
records drop 78.2%; split retains 1,473,136 bytes of distance doubles
versus 1,768,704 bytes joined (excludes object overhead). Adaptive split
is 2.41x faster than legacy split for nearest-distance evaluation, but
only 1.17x faster end-to-end because global Skia fill classification now
dominates. Compared with historical joined end-to-end, it is 5.71x
faster. Palette and composition are fused as before. No new parallel
workers are used for fill or nested computation.

| Stress counter run | Groups considered | Groups rejected | Primitive evaluations |
| --- | ---: | ---: | ---: |
| Legacy joined (pre-change) | 174,659,520 | 145,261,898 | 705,542,928 |
| Legacy split (pre-change) | 7,160,398 | 5,221,674 | 46,482,901 |
| Adaptive joined | 38,027,136 | 25,416,641 | 302,651,880 |
| Adaptive split | 1,711,612 | 805,214 | 21,572,667 |
| Adaptive cap 16 split | 1,711,612 | 805,214 | 21,572,667 |

Rejection and primitive evaluation share a timed inner loop; measuring
each separately would distort it. Longer chords lower rejection rates
but still reduce actual evaluations. Cap 16 did not change this
specimen's geometry. There is no evidence here for enforcing it.

| Compact serial configuration | Expanded | Regions | Samples | Nearest ms | Fill ms | Total ms | Primitive evaluations |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Legacy joined | 1,016 | 1 | 17,381 | 231 | 9.4 | 273 | 4,347,464 |
| Legacy split | 1,016 | 2 | 9,723 | 81 | 5.1 | 118 | 1,485,185 |
| Adaptive joined | 173 | 1 | 17,381 | 122 | 11.1 | 181 | 2,063,688 |
| Adaptive split | 173 | 2 | 9,723 | 36 | 8.6 | 83 | 595,223 |
| Adaptive cap 16 split | 173 | 2 | 9,723 | 36 | 8.5 | 78 | 595,223 |

Compact retains 77,784 split distance bytes versus 139,048 joined.
Legacy split has zero RGBA differences against legacy joined in both
specimens. Adaptive joined and split show the same max/mean absolute
RGBA difference vs historical joined (stress 0.110908 / 0.000699504;
compact 0.118975 / 0.000349519, across all channels and output pixels).
These are not an RGBA guarantee for arbitrary treatments: narrow bands
can amplify tiny distance changes.

The ornamental specimen (320x250) gives 2,044 historical segments,
140 adaptive at 0.8 and 64 adaptive at 4. Observed nearest scan times
943, 161 and 60 ms respectively (four workers; specimen ran during
the compact benchmark). Max/mean unsigned distance changes versus
historical are 0.47106 / 0.11983 px at 0.8 and 2.72063 / 0.61889 px
at 4. Coarse outlines visibly facet while Skia winding stays exact.
The default 0.8 remains a useful artistic compromise; text can set
0.02–32 source pixels and the slider projects 0.1–4. For fine counter
detail use a smaller value. Keep the adaptive uncapped path by default.

Further work: profile fill classification, possibly localized exact
classification with conservative contour grouping. Don't approximate it
with the expanded polygon silently; preserve global fill semantics.
There is not yet a reason to add spatial trees or a simplification pass.
Existing polygonal path simplification remains an independent problem.

### Caller-supplied expansion budget

For imported geometry, `Expand(detail, maxSegmentLength, maximumPrimitives)`
adds a total output record budget; throws on exceeding it rather than returning
partial geometry. The previous overloads retain their original contracts.
