# Skia PathAdapter interoperability · December 23, 2026

NewLib's existing mathematical path renderer can now consume Skia font
outlines, SVG path data and procedural geometry through
`NewLib_Skia.SkiaPathAdapter` in **NewLib_Crystal**. The core PathAdapter
remains independent of Skia.

- Curve expansion now considers control-point excursions in output space.
- `Compute` prepares transformed primitive geometry once, preserving
  directed-distance semantics and Lightning batch slicing.
- `IsExpanded` exposes readiness for `Nearest` and `Compute`. Unexpanded
  Bézier records now cause a descriptive exception rather than being
  interpreted as circles. Use the adapter returned by `Expand(detail)`.
  The existing storage-coordinate `BoundingBox` remains unchanged;
  `OutputBoundingBox` provides output-coordinate bounds.

See the [developer guide](DotNet/Libs/NewLib/NewLib_Crystal/SkiaPathAdapter.md)
for font acquisition, fill rules, tolerances, ownership, benchmarks and
the headless artistic rendering specimen.

## Build and try it

After merge, from an entered NewAge workspace:

```bash
newage_refresh.sh &&
newage_all_build_managed.sh Debug
newage_test.sh managed NewLib Debug
```

Only NewLib changes in this milestone. There are no new native ABI or
manifest requirements; compatible staged JWCEssentials and
CrystalCatalystLibrary builds can be reused. Rebuild managed consumers of
NewLib to pick up the geometry improvements.

From the NewLib repository, generate PNGs in a fresh output directory:

```bash
dotnet run --no-build --project DotNet/Libs/NewLib/PathArtSpecimen -- PathArtwork "DejaVu Serif" 4
```

Choose a locally installed typeface (e.g. Georgia on Windows). The
optional worker count of zero selects serial execution. Existing output
files are protected. No native window is needed.

Explore the generated [lettering](DotNet/Libs/NewLib/PathArtSpecimen/artwork/lettering.png)
and [ornament](DotNet/Libs/NewLib/PathArtSpecimen/artwork/ornament.png).
Both use NewLib's nearest-path field, Palette and straight-alpha FEisel
composition, rather than Skia drawing the artistic effects directly.
