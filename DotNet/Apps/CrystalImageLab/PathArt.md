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
JSON persistence, directed interpretation, full SVG fidelity and factory
promotion remain separate work.


## Prepared fill classification

Silhouette now uses [PreparedFill](../../Libs/NewLib/NewLib_Crystal/PreparedFill.md)
to classify the original Skia geometry, independent of the expanded
PathAdapter. Each integer sample row has conservative original-curve
boundary intervals. Skia Contains evaluates every sample in those intervals
and one representative per boundary-free gap. Independent SVG fill elements
are ORed; unfilled elements contribute contour distance only. Centerline
never requests classification. Implicit fill closures do not become
distance primitives.

Preparation is lazily retained with acquired geometry, not expanded geometry.
Changing geometric detail or enlarging palette coverage recomputes distances
as needed but can reuse prepared fill; source geometry or preview scale
changes replace it. No persistent full classification mask is retained;
rows apply signs in place. Existing signed-field cache hits skip both
distance and classification. The inspector's completed field timing includes
fill preparation and classification; the worker snapshot additionally
distinguishes nearest, preparation, classification and native query count.

Run the full production-pipeline comparison with
`CrystalImageLab --path-art-fill NEW_OUTPUT_DIRECTORY 4` (or `1` for serial).
It writes a twelve-line typography composition, a few large glyphs, SVG
ornament and mixed-fill specimens, plus a four-panel classification diagnostic
(reference, prepared, raster candidate, differences). It fails on any
float RGBA disagreement with the old pipeline. See the PreparedFill guide
for scope, fallback and ownership.

![The Art of Discovery — twelve-line full-resolution Moonlight treatment](artwork/prepared-fill-twelve-lines.png)

![Fill diagnostic: reference, prepared, raster, differences](artwork/prepared-fill-classification.png)

The mask diagnostic uses an even-odd path with straight edges, a hole,
and a cubic; 32,000 integer samples. Non-antialiased Skia rasterization
with a half-pixel translation differed from native Contains at **189**
samples (yellow). Prepared fill differed at **zero**. Raster drawing took
3.23 ms (including bitmap allocation, excluding readback), native Contains 4.72 ms, prepared
0.27 ms preparation plus 2.90 ms classification in the four-worker run.
The diagnostic itself is serial. The selected approach is not a thresholded
raster mask and does not approximate winding.

### Representative production measurements

Linux container, .NET 10 Debug, unchanged adaptive detail 0.8, Moonlight
treatment scale 1, font as resolved on the machine. Times in milliseconds;
single observations, not a statistical benchmark. The twelve-line specimen
uses fitted text on a 1024² destination, but local field coverage is smaller
than the destination. Other glyph specimen also uses 1024²; SVG uses 640².
The reference and prepared configurations differ only in classification.
Geometry acquisition includes conversion to PathAdapter. Space is normalized
before distances; reported field time excludes the separately timed partition
stage. Timings include ordinary managed/Skia overhead and can vary with load.

| Four workers | Original records | Expanded edges | Regions | Field samples | Field bytes | Ref fill | Prepared fill | Ref field | Prepared field |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Twelve lines | 14,538 | 7,801 | 1 | 481,383 | 3,851,064 | 17,632.66 | 4,570.41 | 51,296.37 | 36,989.01 |
| Few glyphs | 440 | 345 | 1 | 92,178 | 737,424 | 115.86 | 17.71 | 331.77 | 248.02 |
| Ornament | 300 | 108 | 1 | 237,133 | 1,897,064 | 68.63 | 22.37 | 418.03 | 356.02 |
| Disconnected | 384 | 128 | 4 | 98,881 | 791,048 | 18.56 | 10.71 | 60.51 | 53.81 |
| Mixed fill | 109 | 104 | 1 | 285,496 | 2,283,968 | 38.43 | 13.61 | 261.43 | 252.75 |

| Four workers (ref / prepared) | Acquire | Expand | Partition | Nearest | Fill prep | Fused treatment | Total |
|---|---:|---:|---:|---:|---:|---:|---:|
| Twelve lines | 24.30 / 14.66 | 10.43 / 5.47 | 14.97 / 10.54 | 33,662 / 32,401 | 0 / 16.74 | 89.88 / 90.89 | 51,436 / 37,111 |
| Few glyphs | 5.95 / 5.42 | .13 / .11 | .61 / .18 | 215.89 / 230.11 | 0 / .17 | 65.63 / 55.63 | 404.12 / 309.39 |
| Ornament | 8.27 / 1.23 | .35 / .03 | .37 / .07 | 349.32 / 331.37 | 0 / 2.25 | 27.89 / 22.18 | 455.44 / 379.56 |
| Disconnected | .53 / .52 | .04 / .04 | 3.54 / .15 | 41.89 / 43.01 | 0 / .04 | 26.98 / 26.14 | 91.62 / 80.68 |
| Mixed fill | .55 / 1.21 | .05 / .05 | .03 / .03 | 222.97 / 238.28 | 0 / .69 | 29.23 / 37.89 | 291.32 / 291.97 |

| Four workers | Actual prepared native calls | Ambiguous samples | Prepared payload bytes | Peak scratch payload bytes |
|---|---:|---:|---:|---:|
| Twelve lines | 91,536 | 75,087 | 285,680 | 3,639 |
| Few glyphs | 10,651 | 9,056 | 8,128 | 1,337 |
| Ornament | 35,559 | 22,426 | 1,284 | 673 |
| Disconnected | 29,008 | 28,591 | 1,008 | 305 |
| Mixed fill | 47,091 | 32,750 | 932 | 700 |

All five final float RGBA outputs matched the reference exactly. For the
single-path twelve-line case the native containment call count fell from
481,383 to 91,536 (81% fewer), fill including preparation was 3.84× faster
and end-to-end was 1.39× faster. For SVG the old reference visits multiple
elements until the first hit; its actual native call count was not instrumented.
For the twelve-line case a separate post-render diagnostic measured palette
evaluation 221 ms and composition 133 ms (serial, separate temporary color
grid; not the production fused pass). Prepared memory is in addition to the
identical field storage, excludes object headers/temporary preparation
storage; no image-sized persistent mask. Small mixed-fill specimens may
show little end-to-end improvement because other stages dominate.
With fill accelerated, nearest-distance evaluation is the principal dense
workload cost again.

### Serial comparison

Same field dimensions, expanded primitive counts and preparation memory.
All five images again matched reference exactly; serial and four-worker
PNG outputs also matched (see reproducible command). The dense sample shows
that reducing containment calls is useful even without Lightning: fill
including preparation went from 18.25 s to 4.38 s (4.17×), end-to-end
80.08 s to 67.48 s (1.19×).

| Serial (ref / prepared), ms | Acquire | Expand | Partition | Nearest | Prep | Fill | Field | Fused treatment | Total |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Twelve lines | 22.84 / 19.16 | 8.47 / 5.98 | 12.20 / 10.94 | 61,484 / 62,771 | 0 / 6.76 | 18,245 / 4,370 | 79,732 / 67,149 | 302.72 / 293.58 | 80,079 / 67,479 |
| Few glyphs | 5.78 / 7.73 | .23 / .12 | .42 / .18 | 644.06 / 679.15 | 0 / .20 | 76.32 / 17.51 | 720.43 / 696.88 | 198.45 / 181.01 | 925.35 / 885.97 |
| Ornament | 5.49 / .97 | .03 / .60 | .09 / .10 | 1,108.43 / 1,166.16 | 0 / 2.79 | 80.31 / 12.08 | 1,188.77 / 1,181.08 | 74.91 / 68.97 | 1,269.93 / 1,251.80 |
| Disconnected | .71 / .35 | .04 / .04 | 2.43 / .15 | 127.57 / 111.32 | 0 / .04 | 18.53 / 7.18 | 146.25 / 118.60 | 72.65 / 70.64 | 222.14 / 189.82 |
| Mixed fill | .63 / .72 | .05 / .41 | .03 / .13 | 538.06 / 634.64 | 0 / .68 | 39.19 / 11.08 | 577.28 / 646.55 | 105.98 / 114.58 | 684.01 / 762.45 |

The mixed-fill serial specimen was slower overall despite faster classification;
measured nearest cost varied even though geometry and sample counts were
identical. Stage times are single observations (not a randomized or repeated
benchmark), so avoid treating the nearest-stage timing difference as an
algorithmic speedup or regression. The fill-stage values include the same
distance-sign conversion work in both cases. The diagnostic raster again
differed at 189 samples, prepared at zero.

### Supplemental prepared-fill smoke

- Paste the twelve-line poem from the specimen source on a 1024² document.
  Fit the text; compare preview and final, and try narrow contour bands,
  translucent treatment and a coarse geometric detail.
- Cycle the Moonlight/Metal palettes and opacity after the field completes.
  Cache reuse must avoid classification; changing detail invalidates distance
  but not the original fill geometry; increasing aura can extend coverage.
- On SVG, try a hole, overlapping elements, open filled curves and
  `fill="none"`. Compare Silhouette with Centerline; the latter has no fill
  cost. Drag, switch documents and close while a worker operates.
- Run the headless specimen with 1 and 4 workers on Wayland and Windows
  to compare your actual font/native Skia environment with its own reference.

## Artistic interchange

Use the Treatment Palette popup to browse swatches and exchange portable
palettes. The Preset popup saves complete Path Art settings, both sources
and their independent scales. See [Semantic JSON](SemanticJson.md) for the
versioned formats, file protection, clipboard behavior and smoke procedure.
