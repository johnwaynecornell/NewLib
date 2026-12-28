# Prepared fill classification

`NewLib_Skia.PreparedFill` (NewLib_Crystal) classifies integer-coordinate
samples using the original Skia path geometry and fill rules. It does not
produce, expand, or alter a PathAdapter.

```csharp
using var path = SKPath.ParseSvgPathData("M0 0 L90 10 L30 80 Z");
var fill = new PreparedFill(path);
var stats = fill.ClassifyRows(-10, -10, 110, 100, (j, inside) =>
{
    // inside[i] is 0 or 1 at (-10+i, -10+j).
    // Consume the row synchronously; it is reused.
});
```

For independently filled paths (e.g. imported SVG elements), pass the
collection of **filled** paths; their classifications are ORed. Do not join
their contours under one fill rule. The classifier borrows the paths, does
not dispose them, and must not outlive their valid geometry. Construct and
use on their owning thread; modifying a path requires new preparation.
It doesn't share Skia state across Lightning workers.

## Strategy

Original line, quadratic, cubic and positive-weight rational conic curves
lie in their control-point convex hulls. Include implicit closing edges,
even when the distance geometry treats an open contour as open. At each
integer sample row, intersect active hulls with a conservatively widened
horizontal strip; mark the resulting intervals (with additional horizontal
headroom). The convex hull is bounded by the extrema of the control points
and the intersections of all their pairwise chords with the strip. The
merged intervals include every possible crossing. Evaluate native
`SKPath.Contains` at every ambiguous sample and at one sample in each gap.
Away from the boundary the fill classification is constant in a connected
gap. For ordinary filled paths, conservative path bounds also reject
irrelevant independent elements before making a native query.

The numerical headroom is at least one coordinate unit, increasing with
coordinate magnitude (2e-6 times the largest coordinate). This is
conservative for the tested Skia single-precision workloads, not a formal
guarantee about every native implementation's internal numerical behavior.
Inverse fill, unsupported/nonfinite geometry, conic weights outside [1e-4, 1e4], extreme
coordinates (outside ±1,000,000) and excessive hull counts (131,072)
fall back to per-sample native containment. The original curves and
fill rules, not expanded PathAdapter segments, establish classification.
A geometry with very broad or overlapping control hulls may approach the
reference query count, with additional interval overhead.

Preparation stores approximately 44 bytes per control hull and a small
record per borrowed element; each call uses one width-byte row and active
hull/interval lists. `Statistics` reports samples, actual native calls,
ambiguous samples and peak scratch payload (not managed headers, temporary
construction arrays or native allocations). There is no full-region mask.
For a collection, zero native calls in a gap outside all element bounds are
possible. Statistics are local, no shared worker counters.

## Alternatives and verification

- A Skia non-antialiased mask can be quickly rasterized, but its edge
  inclusion convention is not the same API contract as `Contains`.
  Translation by half a pixel aligns integer samples with pixel centers;
  it does not establish identical edge handling.
- Computing analytical scanline crossings would require reproducing Skia
  conic/cubic root, winding, tangency and vertex conventions. Existing
  DDA/line rasterization does not solve this original-curve problem.
  The selected hybrid uses scanline intervals only to bound possible
  crossings, not to independently assign winding.
- Approximate nearest distances are not a containment certificate:
  expansion tolerance, conic conversion, implicit closure and partitioned
  geometry can all undermine the proposed bound. This method is independent
  of the distance algorithm and avoids that assumption.

Direct integer-lattice tests compare against native containment, including
curves, transforms, holes, crossing contours, mixed fill rules, unfilled
SVG elements, negative coordinates, inverse and extreme fallback. See
`PreparedFillTests` and `PreparedFillIntegrationTests`. The latter compare
complete float RGBA outputs with the reference pipeline in preview and
final resolution, with different detail, palette scale and boundary policy.

Run `CrystalImageLab --path-art-fill NEW_OUTPUT_DIRECTORY 4` (or 1 for serial)
for a production-pipeline comparison and a mask candidate diagnostic.
The diagnostic PNG has four panels from left to right: native reference,
prepared, raster mask, differences (yellow: mask only; red: prepared).
See [Path Art](../../../Apps/CrystalImageLab/PathArt.md) for measurements
and smoke testing.
