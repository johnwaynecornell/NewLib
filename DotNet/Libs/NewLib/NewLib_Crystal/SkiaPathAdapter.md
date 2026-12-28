# Skia geometry and NewLib path fields

`NewLib_Skia.SkiaPathAdapter` (assembly **NewLib_Crystal**) translates borrowed
SkiaSharp paths into independent **NewLib** geometry. This makes font outlines,
SVG path data and constructed paths available to the existing mathematical
nearest-path renderer without importing Skia into the core library.

## Quick start

```csharp
using NewLib;
using NewLib_Skia;
using SkiaSharp;

using var svg = SKPath.ParseSvgPathData("M 20 30 Q 80 -10 140 30 Z");
PathAdapter geometry = SkiaPathAdapter.Convert(svg);
PathAdapter lines = geometry.IsExpanded ? geometry : geometry.Expand(1.0);
PathAdapter.dpdata[,] field = lines.Compute(160, 100);
double directedDistance = field[30, 80].mv; // [y, x]
bool inside = svg.Contains(80, 30);          // separate fill classification
```

Move, line, quadratic and cubic verbs retain their coordinates and direction.
Explicit close becomes a line to the contour start if necessary. A move starts
a separate contour without connecting it to a previous contour. Move-only
contours and identical-point segments have no edge. The core representation
stores edges rather than contour markers; closure is geometric, not a stored
verb. Open contours remain open even though Skia may implicitly close them for
fill. Negative coordinates and y-down font/SVG geometry are preserved, without
a flip or an origin offset. The SKPath may be disposed immediately after
conversion, unless the caller still needs native fill classification.

Weighted conics use SkiaSharp 3.119.2's
`SKPath.ConvertConicToQuads` counted overload. Weight one is an exact quadratic;
other weights become up to 2^power quadratics (default power 3, allowed 0–5).
This is an approximation independent of subsequent Bézier expansion; raise
the power or transform the Skia path to its intended rendering scale for
demanding shapes. Extremely large transforms may magnify conic error.
Non-finite coordinates and unsupported conic weights are rejected. No new
native library, project manifest or Crystal window is required.

## Expansion and transforms

Set `inputMatrix` before constructing geometry if desired; it transforms
coordinates when primitives are recorded. Set `outputMatrix` before expanding
to establish the final rendering scale. For Skia geometry already converted,
the usual choice is to set the output matrix instead. Both matrices are carried
forward by `Expand`; the returned adapter retains the original stored
coordinates and output transform. The caller can alternatively transform
the SKPath first, useful when retaining the native path for fill classification.

Previously expansion tested only the distance between successive endpoints,
so a curve with coincident endpoints could completely disappear. Expansion
now uses de Casteljau subdivision, checking both chord length and control hull
distance from the **finite** chord in output units. This detects even
collinear backtracking. Curves with short, flat chords are accepted; existing
straight lines and circles are copied intact. No inverse of the output matrix
is required (including a collapsed axis). A finite positive detail is required;
depth 24 and a per-curve limit of 1,048,576 emitted segments guard against
unreasonable requests. Limits throw rather than silently returning an
under-resolved path. These geometric guarantees assume affine matrices and
ordinary finite coordinates; they do not bound the preceding conic approximation.
The single-argument overload retains the original pair of equal constraints.
For independent controls use `Expand(detail, maxSegmentLength)`:
`Expand(.8, null)` checks only control-hull deviation from the finite chord;
`Expand(.8, 16)` also limits each generated chord to 16 output units.
Existing lines and circles never acquire extra subdivisions. See
[adaptive expansion](../../../../docs/PathAdapterDetail.md) for guarantees,
benchmarks, and optional scan counters.

Use roughly 0.5–2 output pixels for experiments. Finer detail increases the
number of nearest-distance evaluations. Re-expand the original after scaling
up. A path without curves is returned by reference, not cloned.

`BoundingBox` remains the legacy stored-coordinate box (raw Bézier control
hull, not exact extrema). `OutputBoundingBox` is its output-coordinate
counterpart, conservatively bounding raw control points or expanded endpoints.
For circles it follows the legacy radius calculation used in `Nearest`.
Empty geometry returns positive/negative infinity bounds. Circles are not
changed to ellipses by the bridge; Skia ovals instead enter as conics.

For composing independently transformed paths and grouping their finite influence,
see [PathAdapter spatial normalization](../../../../docs/PathAdapterSpatial.md).

## Nearest distance is not inside/outside

Check the read-only `IsExpanded` property before calling `Nearest` or
`Compute`. It reports whether the path is free of unexpanded Bézier records,
including empty paths and paths consisting of lines and/or circles. It is
derived from the existing `containsCurve` field, not a second state variable.
As with the original field, callers directly editing the public path storage
must keep its state consistent. It does not certify a particular geometric
tolerance after a transform change.

Unexpanded Bézier records were previously misinterpreted as circles; both
calls now reject that misuse explicitly and tell the caller to use the
adapter returned by `Expand(detail)`. The original curved adapter remains
unexpanded. A line from (0,0) to (10,0) gives +3 at (5,3) and -3 at (5,-3);
reversing its direction or reflecting the geometry changes the side sign.
Outside a segment's projection, the signed magnitude is the distance to
the closest endpoint. The existing nearest primitive tie-breaking and circle
sign conventions are retained. Sharp corners, overlapping or disconnected
contours, and holes can change which primitive wins. In particular, a hole
with the same winding direction as its outer contour can be outside under
even-odd fill but inside under winding fill, without changing the nearest
edge sign. Open paths have no inherent interior.

For artistic interior/exterior treatments keep a separate classification,
e.g. `SKPath.Contains(x,y)` using the matching path transform and fill rule.
Use `Math.Abs(mv)` for magnitude and assign an application-specific sign
from the fill result. Do not overwrite the original directed distance.
Empty geometry has index -1 and infinite distance. Neither nearest queries nor
the converter carry Skia fill rules, inverse fill, or stroke paint semantics.
To render stroke outlines, obtain the stroke geometry first.

## Font outlines

The existing Crystal renderer provides the typeface and borrowed cached font:

```csharp
var renderer = new CrystalSkia.net.AnsiSkiaRenderer { FontFamily = "DejaVu Serif" };
var face = renderer.TypefaceForGlyph("Q");
var font = renderer.GetFont(face, 96, false, false);
if (font.ContainsGlyphs("Q"))
{
    using var outline = font.GetGlyphPath(font.GetGlyph('Q'));
    if (outline != null)
    {
        var geometry = SkiaPathAdapter.Convert(outline);
        // Baseline-relative geometry; place at final size and expand.
    }
}
float advance = font.MeasureText("Q");
```

`GetTextPath(text, origin)` supplies positioned outlines for simple text.
Advance must be maintained independently (spaces may have no path but have
nonzero advance). Missing glyphs and color/bitmap-only glyphs may lack
outlines; check glyph availability and null/empty results. This is not
shaping, ligature selection, bidi, kerning or paragraph layout infrastructure.
For complex text, shaped glyph IDs and positions must come from a suitable
layout engine. A native bold/italic face can be supplied where available;
renderer flags set synthetic Embolden and SkewX, which need not have identical
outline and raster behavior. The Linux DejaVu Serif specimen at size 96
observed ordinary A bounds width 70.83, synthetic bold width 73.83,
synthetic italic width 72.07; ordinary and bold advance 69, italic 69.33.
Both flags affected the extracted outline in this environment. Do not
generalize that result to every font or Skia backend. Use real styled
typefaces for predictable outlines.

`CrystalFontFileFallback` optionally resolves caller-supplied files before
installed families. Keep the fallback and renderer alive for outline
extraction, do not dispose or alter their cached typefaces or fonts, and do
not share the mutable renderer caches across threads. Dispose caller-owned
SKPath objects. The bridge does not depend on renderer, GlyphContext or
GlyphInstance: those realization facilities serve presentation, not outline
conversion. The historical FreeType specimen uses MoveTo/LineTo/Bezier and
a coordinate flip suited to FreeType; it is a useful reference but not a
dependency here.

## Artistic specimen and performance

From a configured NewAge workspace (dependencies staged), build NewLib with
`./Dev/build_managed.sh Debug` and run:

```bash
dotnet run --project DotNet/Libs/NewLib/PathArtSpecimen -- /tmp/path-art "DejaVu Serif" 0
dotnet run --project DotNet/Libs/NewLib/PathArtSpecimen -- /tmp/path-art-parallel "DejaVu Serif" 4
```

Use an installed font family on Windows, e.g. "Georgia", and a new output
directory. Optionally set `PATH_ART_FONT_FILES` to a platform-path-separator
delimited list of font files to exercise Crystal font fallback. The headless
specimen reports resolved font, synthetic style metrics, segment count,
expansion, field (including fill classification), and palette durations.
It writes two PNGs, lettering on a dark FEisel and a floral ornament on a
transparent FEisel; existing files are refused. It uses integer sample
coordinates to match PathAdapter.Compute. PNG export explicitly clamps and
quantizes only the export bitmap; authoritative FEisel samples remain float
straight RGBA. Palette coordinates are clamped to [-1,1], not color channels.

The specimen's `ArtField` is intentionally sample-local: calculate the
directed field once, optionally a separate fill mask, then apply one or more
palettes and straight-alpha source-over to an FEisel. No legacy alpha-blended
Blt is involved. Palette interpolation is existing straight RGBA interpolation;
palette alpha is assumed to be in [0,1]. Recoloring doesn't require a new field.
`Compute` already uses Lightning row slicing, serial if no thread-local batch
is set. The sample owns a batch when requested, and calls Exit and clears its
thread-local reference. Do not mutate geometry or its matrix during computation.

Cost remains O(width × height × expanded primitives). The field scan now
prepares immutable transformed endpoints, lengths, rotation coefficients and
circle radii once per Compute call. It shares the original distance and
tie arithmetic with direct Nearest; no approximation or sign change is
introduced. Lightning slices share the prepared array read-only. A dpdata field stores
four doubles and an integer (typically 40 bytes/pixel), plus array overhead;
the separate boolean mask is about another byte/pixel. At large resolutions
this is material. Geometry and field reuse are the first wins; spatial
acceleration or an alternative compute backend are possible future directions,
with no backend framework required now.

### Measured specimen (Linux x64, .NET 10 Debug)

One run per configuration on the development scratch host; field time includes
native fill classification, not PNG encoding. Timing is illustrative, not a
portable target.

| Image | Expanded primitives | Before serial | Prepared serial | Before 4 workers | Prepared 4 workers |
| --- | ---: | ---: | ---: | ---: | ---: |
| Lettering 528×154 | 998 | 22.35 s | 4.10 s | 5.42 s | 1.06 s |
| Ornament 320×250 | 898 | 20.45 s | 3.53 s | 4.58 s | 0.94 s |

Palette application took 15–33 ms in the prepared runs. All four generated
PNG pairs (before/after and serial/four workers) were byte-identical for each
image. Exact dpdata equivalence to direct Nearest is also covered by tests.

![Font outline field](../PathArtSpecimen/artwork/lettering.png)

![SVG outline field on transparent background](../PathArtSpecimen/artwork/ornament.png)

## Verification

```bash
newage_test.sh managed NewLib Debug
# Or directly from NewLib's root:
dotnet test DotNet/Libs/NewLib/NewLib_Crystal.Tests --no-build
```

On Wayland and Windows, use the headless specimen from a correctly built
NewAge workspace. Verify installed font selection and A/O/B/g/Q outlines,
spaces, interior counters, the italic/bold metrics, transparent ornament
edges, and PNG appearance in an image viewer. Try a supplied font file and
compare serial/parallel results. The new tests do not require a native
window; the existing managed suites exercise the application regressions.

## SVG contour acquisition

For bounded geometry-only SVG import see [SvgPathGeometry](SvgPathGeometry.md),
which preserves original independently filled paths, transform placement and
viewBox reference bounds before conversion.
