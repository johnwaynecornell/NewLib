# Path Art — Typography and SVG

Path Art is the former Typeset operation broadened to two geometry sources.
The historical operation ID `typeset`, internal TypesetOperation/cache
names and typography command-line specimens remain compatible. This
milestone does not add a second rendering pipeline.

## Studio workflow

Select Path Art with a source document open. Typography, SVG, Placement
and Treatment are inspector pages, in that order; navigating between them does NOT
switch the active geometry source. Use **Use Typography** or **Use SVG**
to switch. The active source is always shown in the description row.
Selecting a specimen or successfully importing its markup explicitly
activates SVG. Both source configurations retain their committed values.
Position, rotation, anchor, detail, palette and opacity are shared. The
operation inspector uses a thin Ion frame, modest padding and a separator
between operation selection and the active configuration.

On the SVG page:

- **Specimens** opens a scrollable graphical CrystalList popup with twelve
  original specimens. Click/Space accepts, Escape or outside click cancels.
  Open curves are marked with a Centerline suggestion; selection writes
  markup, not an implicit interpretation or palette change.
- Enter a file path (spaces and Unicode are accepted) and select Load SVG.
  Import reads the contents and validates before committing. A failed import
  leaves the previous source and any existing draft intact. No subsequent
  file dependency. Limit 1 MiB bytes, 262,144 UTF-16 code units.
- **Edit SVG** expands a multiline CrystalTextEditor; paste or edit markup.
  Valid edits commit immediately with the existing 120 ms preview debounce.
  Invalid/incomplete drafts do not replace the last committed markup/preview
  and block Apply while SVG is active. Revert draft restores committed
  markup, and hiding the editor does not change its authority. Inactive
  source drafts do not block the other source.
- SVG size is a fraction of the destination's shorter axis, mapped to the
  reference rectangle's longest dimension (default .75; .01–4). Aspect
  ratio is maintained; 1 fits the reference within the short side. A viewBox
  supplies the reference, otherwise content bounds do. Position is relative
  to the document, anchor/rotation shared with Typography. The viewport
  itself is not a clip mask; output is clipped to the destination.
- Geometric detail is still source-image pixels. Less detail tolerance
  means more faithful curves; larger numbers encourage polygonal styling.

The popup borrows cached path presentations, draws the actual contour
geometry at thumbnail scale and owns/disposes the parsed paths after
CrystalList disposal. GlyphInstance is not necessary for these vector
thumbnails. It is a candidate for future composition/factory work, not
a new promotion in this branch.

## Interpretation

| Mode | Distance passed to treatment |
| --- | --- |
| Silhouette | Positive inside any independently filled element; negative outside; 0 at the treated contour |
| Centerline | Negative unsigned nearest-contour distance on either side; 0 at the contour |

All authored contours remain treated, even within overlapping regions.
This is not a Boolean union that removes internal edges. Each element's
even-odd/nonzero fill rule is retained and silhouette combines their
classifications by logical OR. Fill-none contours contribute distance but
not inside regions. Open paths do not gain artificial closing segments;
an open filled path may have an implicit fill edge that is not a treated
contour. Centerline avoids all fill classification and works naturally for
open mathematical paths; it uses only the nonpositive part of the palette.
Historical directed distance remains available at the PathAdapter level;
a third asymmetric interpretation is deferred.

[The supported SVG geometry subset and security limits](../../Libs/NewLib/NewLib_Crystal/SvgPathGeometry.md)
contain the reusable acquisition contract. For example:

```xml
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100">
  <g transform="rotate(15 50 50)">
    <rect x="8" y="8" width="84" height="84" rx="14"/>
    <path fill-rule="evenodd" d="M20 20 H80 V80 H20 Z
                                  M34 34 H66 V66 H34 Z"/>
    <path fill="none" d="M10 50 Q50 0 90 50 T10 50"/>
  </g>
</svg>
```

Paint colors, opacity, and stroke widths do not select the artistic palette.
Complex illustration features such as CSS, filters, embedded images, text,
use/defs and external resources are rejected explicitly rather than partly
rendered. SVG interpretation is about contours, not SVG paint fidelity.

## Palette treatment scale

Treatment offers Ion, Moonlight, Ember and **Metal**. Metal is the exact
eight-stop, extended-range bronze/green palette used in the metallic
botanical and crystal gallery specimens. Choosing a preset changes only
the palette definition, not the source or either palette scale.

Treatment has an independent **Palette scale** numeric input (default 1,
valid .001–1000), with an **Identity** action. The two geometry sources
have independent authoritative scale parameters; the palette definition
itself is shared. Changing font size, SVG size, anchor or rotation does
not overwrite either scale.

```csharp
var color = palette.Evaluate(distanceInSourcePixels / paletteScale);
```

Scale 2 doubles the physical width of each authored distance band and finite
aura; scale .5 halves it. Stop positions, automatic distribution, endpoint
policies, alpha and extended RGB values remain exactly as authored.
There is no implicit link to font or geometry size, and no additional
slider or arbitrary "scale from size" convention.

A finite exterior influence radius and integer-grid guard are scaled
consistently before spatial partitioning. The lower held visible endpoint
remains unbounded and disables finite splitting; out-of-field samples use
the constant held endpoint. Enlarging scale may join regions or grow field
coverage; reducing it reuses adequate coverage. Geometry and expansion
are untouched. Scaled influence and clipped sample budgets remain guarded.

## Background and cache

Both sources use the same independent preview/final worker caches:
acquired geometry, adaptive expansion, finite partitions and compact
signed double fields, palette lookup and straight-alpha FEisel composition.
SVG placement uses the same source-pixel distance semantics as Typography.
Interpretation changes rebuild signed fields but retain acquired/expanded
geometry; source changes reacquire geometry. Color, opacity and scale
reuse adequate fields; changing detail re-expands. Translation reuses
eligible local coverage. Exact SVG fill classification uses retained
individual paths; centerline bypasses it. Finite centerline partitioning
allows open contours; silhouette conservatively requires closed chains.
Existing 8 Mi-sample budget and new SVG expanded-primitive budget guard
allocation. No cancellation or fill acceleration is introduced.

The busy cursor, pending snapshot coalescing and stale completion rejection,
dragging and document ownership/closure policies remain the same. The
completed diagnostics identify the actual source, preview/final, detail,
edge/region/sample counts and time or cache hit.

## Artwork and performance

Run headlessly from a built and entered NewAge workspace:

```bash
CrystalImageLab --path-art-specimen FreshPathArt 4
CrystalImageLab --path-art-specimen FreshPathArtSerial 0
CrystalImageLab --typography-specimen FreshTypography 4
```

The command writes six original PNGs, a combined sheet and two headless
studio screenshots without overwriting existing files. All are made by
the real Path Art field pipeline; no raster SVG painting. The polar wave
background is an original procedural FEisel specimen.

[Six artistic specimens](artwork/path-art.png) ·
[Graphical specimen popup](artwork/svg-specimens.png) ·
[Path Art studio](artwork/svg-studio.png)

Representative Debug Linux observations, 400×320 source, four workers,
0.8px detail. Timings are individual wall-clock specimens, not performance
guarantees. Fill classification is skipped entirely in centerline mode;
timing noise and different background load affect nearest scan timings.

| Geometry | Palette scale | Edges | Regions | Samples | Silhouette field ms | Centerline field ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Radial rosette | .35 | 153 | 1 | 75,330 | 200 | 165 |
| Radial rosette | 2 | 153 | 1 | 98,270 | 206 | 127 |
| Nested medallion | .35 | 48 | 1 | 64,009 | 38 | 25 |
| Nested medallion | 2 | 48 | 1 | 85,849 | 57 | 36 |
| Disjoint moons | .35 | 128 | 4 | 19,798 | 18 | 10 |
| Disjoint moons | 2 | 128 | 4 | 47,653 | 40 | 24 |
| Lissajous (unfilled) | .35 | 360 | 1 | 62,001 | 179 | 196 |
| Lissajous (unfilled) | 2 | 360 | 1 | 82,369 | 168 | 297 |

The rosette's silhouette classification alone took ~45–46 ms; medallion
~10–15 ms; disjoint moons ~4–7 ms. Unfilled paths have no interior
classification work beyond iteration; the timing variation on Lissajous
does not establish centerline as intrinsically faster in every case.
Denser typography remains a motivating workload for the separate fill
classification milestone. The complete per-stage logs are reproduced by
the command. No optimization to Skia winding is attempted here.

A separate serial run produced byte-identical PNGs for all six artworks.
For example, at scale 2 the rosette field took 349 ms silhouette / 302 ms
centerline serially, versus 154 / 104 ms in a subsequent four-worker run.
Disjoint moons at the same scale took 77 / 73 ms serially and 50 / 23 ms
with four workers. These are representative single observations.

## Wayland and Windows smoke

1. Open a photo or existing CrystalKaleidoscope PNG; choose Path Art.
2. Typography should behave as before. Navigate SVG without switching;
   choose a specimen; test mouse and keyboard selection, scroll and Escape.
3. Load a local SVG with spaces/Unicode in its path. Rename/delete the file
   and continue working. Try malformed XML and an unsupported element.
4. Expand markup, paste valid and invalid multiline input, scroll; invalid
   active drafts must not enable Apply. Revert and collapse. Switch sources.
5. Use Centerline on Spiral and Silhouette on Rosette/Medallion. Change
   size, detail, anchor, position, rotate and drag while processing.
6. In Treatment edit the palette, set scale .5/2, check adequate-field cache
   reuse and larger coverage rebuilding; Identity returns 1. Switch back to
   Typography and verify its scale was retained.
7. Try wide/narrow window, switch tabs during preview, Apply and verify the
   independent image, export protection and Keep/Discard closure while
   the worker is active. Repeat serial and --workers 4.

Native-window testing is reserved for the maintainer. Headless layout,
popup interaction and background processing are covered by managed tests.
JSON persistence, directed interpretation, full SVG fidelity, factory
promotion and fill acceleration remain separate work.
