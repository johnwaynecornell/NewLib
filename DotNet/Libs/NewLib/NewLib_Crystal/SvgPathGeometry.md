# SVG contour acquisition (NewLib_Crystal)

`NewLib_Skia.SvgPathGeometry` is a geometry-only bridge alongside
`SkiaPathAdapter`. Core NewLib remains independent of Skia. Unlike
CrystalSkia's `SvgSkiaRenderer` (which draws a complete SVG picture), this
offering retains individually filled contours and exposes their original
Skia fill types. It uses System.Xml and existing Skia path primitives,
not another SVG dependency.

```csharp
using var svg = SvgPathGeometry.Parse("""
    <svg viewBox="0 0 100 100">
      <g transform="translate(5 10)">
        <path fill-rule="evenodd" d="M0 0 H80 V80 H0 Z
                                    M20 20 H60 V60 H20 Z"/>
        <circle cx="40" cy="40" r="8"/>
      </g>
    </svg>
    """);
using var placed = svg.Transformed(SKMatrix.CreateScale(2, 2));
var geometry = PathAdapter.Join(placed.Elements.Select(e =>
    SkiaPathAdapter.Convert(e.Path)));
var expanded = geometry.Expand(.8, null, 65536);
bool inside = placed.Contains(80, 80);
```

The document owns each SKPath; `Elements` exposes borrowed read-only
associations (do not mutate or dispose the individual objects).
`Transformed` makes an independently owned geometry and preserves
individual fill types. `Contains` is the union of the individual filled
element classifications, not a Boolean union of contours. Thus different
winding and even-odd rules and holes survive; independently overlapping
filled elements never cancel each other. `fill="none"` elements retain
their contours but do not contribute to inside classification. No
artificial closure is inserted into the nearest-path geometry; open
filled shapes use Skia's usual implicit closure for classification only.

Supported subset:

- SVG root, groups, path data (Skia's SVG path syntax), rectangles with
  optional radii, circles, ellipses, lines, polygons, polylines.
- Root viewBox or content bounds; numeric root width/height or px accepted
  as metadata, not canvas dimensions. Centered aspect-preserving reference
  bounds, no viewport clipping. Nested SVG viewports and alternative
  preserveAspectRatio modes are rejected.
- Affine transform lists on root, groups and elements: matrix, translate,
  scale, rotate (including pivot), skewX, skewY. SVG composition order.
- Inherited fill-rule (nonzero/evenodd), fill=none/inherit; otherwise
  original solid fill/stroke colors, stroke width and opacity are not
  artistic treatment. Stroke outlines are NOT expanded to painted areas.
  title/desc text and id are accepted as inert metadata.

Strictly rejected: DTDs, processing instructions, external references,
scripts, text geometry, CSS/style/classes, defs/use, clip/mask, gradients,
patterns, raster images, filters, foreign elements, unsupported attributes.
No resolver or network request. This intentionally differs from a full
SVG renderer: converting a complex SVG may require exporting its outlines
and removing unsupported constructs first.

Limits: 262,144 UTF-16 characters, 512 elements, 24 nested levels, 16,000
Skia control points, bounded finite numbers/coordinates (absolute <= 10^7),
64 transforms in one list. Path Art adds a 65,536 total expanded primitive
budget and the existing 8 Mi-sample field limit. The new overload
`Expand(detail, maxSegmentLength, maximumPrimitives)` checks the output
budget before adding each record and throws rather than returning partial
geometry. Existing expansion overloads remain unchanged. Limits protect
allocation, not universal computation latency.

The geometry source remains self-contained markup. Use `PathAdapter.Join`
after acquisition to retain authored contours and expand at final scale.
Use `Split` for finite influence only under a suitable interpretation
policy. Do not retain one application's palette or preview policy here.
