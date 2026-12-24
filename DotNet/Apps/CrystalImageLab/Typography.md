# Typeset — artistic geometric field rendering

Choose **Typeset** with an active image. The editable overlay is distinct
from the underlying FEisel (cyan frame and status); Apply generates an
independently owned result tab at source resolution. The generated document
does not automatically acquire another overlay until the configuration
changes. Export remains protected PNG; no document is modified by preview.

## Artist controls

* Typography: multiline text (including paste), installed font family,
  regular/synthetic bold/italic/bold italic, source-pixel size, letter
  spacing, baseline spacing multiplier, horizontal line alignment, shrink-to-fit.
* Placement: relative X/Y, rotation in degrees around the selected anchor
  (center of the logical advance box or its top left). Drag anywhere in the
  viewport to move text by a relative delta. Auto fit shrinks the advance
  box to 80% of the destination, not an ink-bound or rotated fit. Whitespace
  and line metrics contribute to the box. Position snaps to a sample grid.
* Treatment: Ion, Moonlight, Ember presets; arbitrary stop positions are
  in **source pixels**. Negative = exterior, zero = contour, positive =
  interior. Place a narrow pair near zero for an outline, negative bands
  for a glow, and positive bands for interior coloration. Endpoint Hold
  extends indefinitely; Transparent contributes nothing beyond the end.
  Drag filled anchor markers along the strip; hollow markers select distributed
  stops without anchoring them. The split swatch shows opaque RGB and actual
  transparency, and the RGBA button collapses or expands the exact numeric
  inputs and bounded interaction sliders. Named colors remain a popup.
  The RGB lock links equal channel edits with red as the initial reference;
  alpha is independent and selecting an unequal stop releases the lock.
  Alpha and opacity are [0,1]; RGB may extend beyond [0,1]. See
  [palette contracts](../../Libs/NewLib/NewLib_Crystal/PaletteDefinitions.md).
* Wide windows place the inspector to the left of the image; narrow windows
  stack the inspector and artwork. Three pages keep the controls manageable.
  Invalid drafts prevent Apply; the last valid committed settings drive preview.

## Geometry and distance pipeline

An application-owned temporary AnsiSkiaRenderer resolves the artwork family
and fallback independently of the UI. An owned SKFont per resolved face uses
the Crystal synthetic style convention. It measures actual rune advances and
font metrics; each visible rune contributes a path with baseline and bearings.
A font that lacks a visible outline still contributes its advance. Fonts
and temporary renderer typefaces are released after extraction. No renderer
cache is shared with the native window thread. Font-file fallback is not
configured by this application's current font family control. There is no
FreeType-specific dependency, shaping, pair kerning, bidi ordering, line wrap,
or color glyph rasterization; use simple left-to-right outline text. Base font
metrics define line spacing. A 512 UTF-16 unit limit bounds accidental work.

Skia paths retain winding classification and holes; independent glyph
contours are combined in a winding path. NewLib_Skia.SkiaPathAdapter copies
the paths; Expand uses an output-space 0.8-pixel chord/control hull tolerance.
PathAdapter.ComputeDistances computes directed nearest distance with prepared
primitives and consecutive conservative bounding groups, preserving original
candidate order and near-tie rules. The worker classifies each integer point
with the retained SKPath fill rule; magnitude is converted into source pixels
and sign is positive inside. This does not change historical PathAdapter.mv.

The worker owns independent preview and final field caches, keyed by immutable
typography configuration, source dimensions and preview scale. The local
integer distance grid uses double (8 bytes/sample instead of dpdata) with
origin and coverage. Empty outline geometry contributes nothing. Position,
palette colors, opacity and endpoint policy do not invalidate adequate
coverage. Stop edits that need a farther exterior expand field coverage;
geometry is retained. Smaller regions reuse larger existing caches. When
the full local field exceeds 8 Mi samples, generation intersects it with the
destination; if the intersection still exceeds that budget it reports an error.
A far exterior sample outside adequate computed coverage uses the lower
endpoint policy, not a fabricated numerical distance. The full document
remains affected for Hold. Large canvas/auras can require a clipped
recomputation when moving; this is not an unbounded field cache.

## Responsiveness and ownership

A 320-pixel longest-side preview produces an independent transparent overlay,
then scales it to the fitted source viewport. 120 ms debounce coalesces
rapid committed changes; one existing ProcessingWorker receives the snapshot
and source identity. Obsolete completions cannot replace the current settings
or other documents. While a newer request is pending, the previous overlay
may remain visible with an updating status. Switching documents/operations
withdraws it. Editing positions reuses the field and re-applies the palette,
not nearest-path geometry. During dragging the existing overlay translates
immediately as an approximation; the worker then fills newly exposed regions. Apply waits for the active worker request; final calculation
uses full source resolution and a separate cache. The existing Lightning
batch, orbit cursor and safe close protocol are reused. A running algorithm
is not interrupted. Forced teardown joins the worker before releasing cached
SKPaths. No UI/native objects are operated from the worker.

Straight alpha source-over composition is computed from double palette channels,
then stored in the independent rgba_f destination. RGB is not clamped;
only display and export quantize. Fully transparent contributions preserve
the source exactly. Source FEisel is never mutated. No persistent layer or
checkpoint is implied.

## Verification and specimen

From an entered NewAge workspace:
```bash
newage_build_managed.sh NewLib Debug
newage_test.sh managed NewLib Debug
CrystalImageLab --typography-specimen FreshArtwork 4
```

The headless command writes three non-overwriting artistic PNGs, a source
and an inspector screenshot, and prints geometry acquisition, expansion,
signed field generation, combined palette/composition timings, and a
separate serial palette/composition measurement. Worker
count 0 means serial. Existing files are not overwritten. The screenshot
is headless, not proof of native-window interaction.

Wayland/Windows smoke: open a photo, select Typeset, type/paste two lines,
choose a locally installed family, change alignment, font style and spacing.
Check the counter of O/B and whitespace. Drag artwork while preview runs;
change text and switch tabs before computation completes. Test palette
marker selection, anchor dragging, distributing/anchoring, insertion/removal/reordering,
negative stop positions, transparent and held endpoints, RGBA expansion,
slider and numeric edits, and named colors.
Resize between narrow and wide; verify busy cursor restoration and that
Apply creates a new independently exportable image. Try saving to an
existing path and closing during preview/final generation; Keep and Discard
must preserve existing closure policy. Repeat with --workers 4.

### Representative artwork and observations

[Ion](artwork/typography-0.png) · [Moonlight](artwork/typography-1.png) ·
[Ember](artwork/typography-2.png) · [Headless studio screenshot](artwork/studio.png)

Observed Debug Linux scratch run, 640×360 source, 320×180 preview,
four Lightning workers, two lines of serif lettering. Time in milliseconds
(wall-clock, single run; not a universal benchmark):

| Stage | Ion full | Moonlight full (larger aura) | Ember full (cache hit) | Reduced preview |
| --- | ---: | ---: | ---: | ---: |
| Acquire geometry | 59 | 0 | 0 | 8 |
| Expand | 12 | 0 | 0 | 4 |
| Distance and winding | 2644 | 3000 | 0 | 416 |
| Palette and composition (fused) | 27 | 39 | 12 | 3 |

The initial ungrouped scan using 0.35-pixel expansion took ~17.3 seconds;
group pruning and the 0.8-pixel expansion tolerance substantially reduce
work while retaining the legacy directed-distance selection arithmetic.
Palette evaluation and straight-alpha composition are fused to avoid
allocating an additional image or quantizing RGBA before composition.
The preview treatment timing is palette application onto transparency;
the full-resolution results time the fused treatment/composition. A second
640×360 run isolated the two serial stages with a temporary double RGBA grid:
27.4 ms for palette evaluation, 19.8 ms for straight-alpha composition. This
measurement is specimen-only; the production path avoids the temporary grid.
