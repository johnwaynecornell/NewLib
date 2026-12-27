# PathAdapter spatial normalization

Core **NewLib**, no Skia or palette dependency. The existing GPU-compatible
primitive block and serialization format are unchanged. This is geometric
composition and conservative partitioning, not Boolean geometry.

```csharp
var a = new PathAdapter { inputMatrix = Mat2D_d.scale(2, 2) };
a.Line(new Pnt2D_d(0, 0), new Pnt2D_d(20, 0));
var b = new PathAdapter { outputMatrix = Mat2D_d.translate(100, 0) };
b.Bezier(new[] { new Pnt2D_d(0, 0), new Pnt2D_d(10, 20),
    new Pnt2D_d(20, 0) });
PathAdapter joined = PathAdapter.Join(new[] { a, b });
PathAdapter expanded = joined.Expand(0.8);
foreach (PathAdapter region in expanded.Split(5))
{
    region.OutputBoundingBox(out var low, out var high);
    // Expand these bounds for your treatment, clip to your destination,
    // then call region.ComputeDistances(width, height, originX, originY).
}
```

## Matrix lifecycle

- Input matrices affect coordinates as construction records them. Resolve
  never applies that matrix again. Output matrices affect evaluated
  geometry, including output-space expansion and nearest queries.
- **Resolve()** independently copies geometry and the evaluated construction
  cursor, with identity matrices. Direction, record kind, invert flag and
  opaque data token are retained. Tokens are copied, not dereferenced,
  cloned or owned. Complete curve records are preserved; malformed sequences
  are rejected. Empty and already-resolved adapters are valid.
- The historic circle radius is the length of the transformed homogeneous
  vector (r,r,1), including translation, rather than the stored r or a
  geometrically transformed ellipse. Resolution encodes that effective
  radius divided by sqrt(2) into the identity-space radius slot; identity
  inputs preserve the stored value exactly. Roundoff is possible. The
  output x/y convention discards homogeneous w, as the existing path
  implementation does; this is not perspective projection.
- Expand before Resolve if the geometry already has its final output matrix,
  or Resolve then Expand. Both measure detail in final output coordinates.
  Floating-point operation order can change subdivisions at a tolerance
  threshold. Neither operation needs a matrix inverse, so collapsed axes
  are supported. Expanding and then increasing output scale can invalidate
  the tolerance; return to the original curve geometry in that case.
- **Join(IEnumerable&lt;PathAdapter&gt;)** appends each adapter's resolved
  records directly, in enumeration order, without connections between
  paths. It retains curve sequences, recalculates expanded state from
  record kinds, and adopts the evaluated cursor of the last input (even
  an empty one). Empty enumeration yields an empty identity adapter.
  Subsequent construction is in evaluated coordinates. Resolve and Join
  own independent record storage.

## Split

| Extent (output units) | Meaning |
| --- | --- |
| null | Keep all records in one resolved adapter, even unexpanded. |
| 0 | Geometry-only conservative grouping. |
| positive finite | Group accounting for rectangular surrounding influence on all sides. |

Negative, NaN and infinite numeric extents are rejected. Finite splitting
requires expanded geometry; the caller chooses the tolerance. Unresolved
adapters are accepted and resolved internally. Empty geometry yields no
regions. Nonfinite evaluated bounds are rejected for finite splitting.

The current block does not record MoveTo transitions. The indivisible unit
is a line or circle, bounded in evaluated coordinates. Closed rectangles
(including touching endpoints) meet if their inflated bounds intersect.
Merge intersecting groups, union their raw bounds, and test again until
no further intersections are possible. Union bounds can reach a previously
separate group, even if no individual segment touches it. Connected chains,
intersecting geometry, nested contours/holes and coincident endpoints thus
merge conservatively. A circle contributes its entire evaluated bounding box.

The simple scan maintains pairwise disjoint influence rectangles, rather than
building a spatial tree. Larger extents can only add joins. Splitting each
result again at the same extent retains one region. A conservative rectangle
can include empty space; no guarantee of minimal geometric partitioning.
The worst case (many mutually disjoint primitives) is quadratic, so profile
before applying to very large scattered geometry.

Every record belongs to exactly one independently owned result. Records
within each region retain original order; regions are ordered by their
earliest original record index. If more than one region results, each cursor
is the endpoint/center of its last record; otherwise the evaluated original
cursor survives. Rejoining recovers evaluated geometry, not necessarily
global record sequence, cursor, indices or the winner of near-ties. In
particular the historical directed distance uses local edge direction and
order-dependent near-tie selection. Do not use Split to replace arbitrary
unbounded nearest queries and do not infer fill from mv.

## Consumer responsibility

A finite extent is a styling assertion, not a clipping or rendering command.
Conservative disjoint influence bounds prevent duplicate contributions only
when the consumer correctly bounds its treatment. For filled contours,
preserve global fill classification; do not separately paint overlapping
halos, infer contour identity from grouping, or assume open/implicit-closure
paths have independent interiors. Raster rounding and curve approximation
need a safety margin. For an indefinitely visible exterior use null or stay
unsplit. See [Typeset](../DotNet/Apps/CrystalImageLab/Typography.md) for a
real consumer which caches compact local double distance fields and falls
back as necessary.

## Diagnostic

Run the existing specimen in a fresh directory:

```bash
dotnet run --no-build --project NewLib/DotNet/Libs/NewLib/PathArtSpecimen -- FreshPathArt "DejaVu Serif" 4 --regions
CrystalImageLab --typography-regions 0
CrystalImageLab --typography-regions 4
```

The optional regions PNG shows cyan geometry, violet geometric group bounds,
dashed amber individual influence bounds and solid white final influence
regions at three extents. It uses the exact same Split contract as consumers.
The typography comparison reports the combined and normalized computation,
sample counts (8 bytes/sample), stage times and maximum channel difference.

![Three extents and their conservative partitions](../DotNet/Libs/NewLib/PathArtSpecimen/artwork/regions.png)

## Observations (Debug, Linux scratch, .NET 10)

The diagnostic has 644 expanded primitives (including the hole of the
left ornament). Resolve + expansion took 1.8 ms. At extents 0, 12 and 35,
there were 3, 2 and 1 groups respectively; grouping took 1.01, 2.16 and
0.85 ms. These are single-run wall-clock observations, not performance
guarantees. See [typography comparisons](../DotNet/Apps/CrystalImageLab/Typography.md#spatial-normalization-comparison)
for actual rendered comparisons.
