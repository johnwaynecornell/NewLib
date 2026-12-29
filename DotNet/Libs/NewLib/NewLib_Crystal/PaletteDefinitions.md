# Arbitrary-domain palettes and CrystalPaletteEditor

Core NewLib's `PaletteDefinition` is an immutable semantic value, independent
of Skia and Crystal. It copies the supplied stops into a read-only collection;
`rgba_d` and `PaletteStop` are value types. Construct a replacement rather
than mutating a shared collection. `Resolved` is prepared once per definition,
and delegates in-range interpolation to the unchanged historical `Palette`.
There is no automatic sorting or normalization to [0,1].

```csharp
using NewLib;
using JWCEssentials.net.Binding;

var treatment = new Parameter<PaletteDefinition>("treatment", new("Treatment",
    "Distance in pixels", new PaletteDefinition(
    [
        new(-12, new rgba_d(0, .3, .8, 0)),
        new(null, new rgba_d(.2, .8, 1, .6)),
        new(0, new rgba_d(1.2, 1, 1, 1)),
        new(8, new rgba_d(.3, .2, .8, 1))
    ], -12, 8, PaletteBoundary.Transparent, PaletteBoundary.Hold)));
rgba_d color = treatment.Value.Resolved.Evaluate(-6);
```

## Resolution

* Positions are arbitrary finite double values. Bounds are finite, increasing,
  with finite difference. Explicit positions aren't restricted by domain bounds.
* Ordered explicit anchors remain in order. Null positions divide the interval
  between anchors evenly. An unanchored first/last entry uses the supplied
  lower/upper domain bound. Consequently a contradictory domain/anchor pairing
  is rejected rather than rearranged. All-unanchored entries span the domain.
* A single unanchored entry resolves to the midpoint; a single anchored entry
  uses its position. Empty palettes, reversed anchors, coincident positions
  (including floating-point collapse), and nonfinite channels are rejected.
  Hard stops and extrapolation are deferred.
* At either exact endpoint the stop color is returned. Outside each endpoint
  independently return its color (Hold) or transparent black (Transparent).
  Infinity is a valid outside query; NaN is rejected.
* Colors are straight channel values, interpolated by historical Palette.
  No channel is constrained to [0,1]; as with the historical interpolation,
  extreme double magnitudes may overflow intermediate arithmetic. A consumer
  may impose stronger constraints when converting into another representation.
* WithStops/WithDomain/WithBoundaries construct and validate entire replacements.
  ResolvedPalette never exposes its mutable historical Palette.

## Crystal presentation

NewLib_Crystal's reusable `CrystalPaletteEditor` implements the canonical
`ICrystalParameterEditor` contract. No FEisel, document or typography policy
is part of this editor.

```csharp
var options = new CrystalParameterEditorOptions(renderer);
var editors = new CrystalParameterEditors(options);
editors.Register<PaletteDefinition>(p =>
    new CrystalPaletteEditor(p, options, namedColorService.Show));
using var editor = editors.Create(treatment);
host.Bind(editor.Host);
// On removal: host.Unbind(editor.Host.Layout), then dispose editor.
```

Explicit construction is equally valid. The third argument is optional:
a named-color selection service returns an entire rgba_f color through a
callback. Text channel drafts use **double** directly rather than routing a
double-precision palette through a float composite editor (which would round
untouched channels). Named colors originate as float values by design. Only
the graphical strip and split swatch clamp to display-compatible values.
The swatch shows opaque RGB on the left and actual alpha over checkerboard
on the right, even when the stop is fully transparent.
The inline RGBA section is expanded by default and can be collapsed; the
swatch, named-color popup and RGB equality lock remain accessible. The lock
starts open. Explicit locking uses the selected stop's red value for all three
RGB channels in one validated whole-palette assignment, without changing alpha.
While locked, text and slider RGB edits change all three channels together;
alpha is independent. An already equal RGB needs no assignment to link.
Unlocking only changes presentation. Selecting a different stop, applying a
named color, or observing an external update never implicitly changes color:
unequal RGB withdraws the link; equal RGB retains it. The lock is editor state,
not palette data. Its open CrystalSlider controls
project the selected double channel onto [0,1]; a gesture changes only that
channel (or all RGB when linked), and text entry remains authoritative over arbitrary finite values.
Out-of-range values are indicated by the extended slider style. Collapse
withdraws the channel controls and any invalid color draft, without changing
the committed color. Composers can allocate according to PreferredRows
(six collapsed, ten expanded); only toggling changes that layout, ordinary
selection, marker and color changes repaint without renegotiating. Button styling and
text editor creation come from the composer's options.

Click strip markers, or use the previous/next stop buttons. Drag near a
filled marker to change its explicit position; dragging hollow markers only
selects them. The displayed span includes the distribution domain and resolved
endpoints and stays fixed during the gesture. Anchors cannot cross other anchors
or collapse distributed intervals; illegal proposals leave the last valid
position in place. Numeric position entry remains unrestricted by that visual
span. The current value and capture are withdrawn safely on external updates
and interaction withdrawal.
Filled circles are anchored, hollow circles distributed. Position accepts
invariant-culture numbers or blank (distributed). Anchor/auto toggles the
selected entry, anchoring at its existing resolved position. Domain controls
set the distribution bounds, not a slider restriction. Add inserts a
distributed copy of the selected color inside the endpoints where possible.
Remove keeps at least one. Left/right reorder full entries; if explicit
anchors contradict the new order the draft is rejected, so distribute those
anchors first. Selection is an index, retained/clamped after external updates
(not a separate persistent stop identity). Control changes make a single
whole-value proposal; an invalid draft does not modify the parameter.
Synchronize and RevertDraft read the parameter without writing. An external
committed change supersedes any draft. The composer withdraws the Host
before disposal; the editor borrows the parameter and owns the controls and
subscription. A popup service remains composer-owned.

## Semantic interchange

The core NewLib assembly exposes `PaletteJson.Capture(definition, name)` and
`PaletteJson.TryParse(json, out document, out error)` for version-1
`NewLib.Palette` envelopes. For nested semantic values, register
`new PaletteDefinitionJsonConverter()` in System.Text.Json options. Both use
the same explicit value format and preserve ordered nullable anchors, authored
domain, independent endpoint policies and double RGBA (including extended RGB).
Resolution is derived on load; no scale, opacity, interpolated data, or
presentation settings belong to the palette.

```csharp
using NewLib;
using System.Text.Json;

var palette = new PaletteDefinition(
    [new(-12, new(0.1, 0.02, 0.2, 0)), new(null, new(0.6, 0.1, 0.9, 0.8)),
     new(0, new(1.2, 1.1, 0.8, 1))], -12, 12, PaletteBoundary.Transparent);
string json = PaletteJson.Capture(palette, "Astral Crystal");
if (PaletteJson.TryParse(json, out var restored, out var error))
    Console.WriteLine(restored!.Value.Resolved.Evaluate(-5));
else Console.WriteLine(error);
var options = new JsonSerializerOptions();
options.Converters.Add(new PaletteDefinitionJsonConverter());
string nestedValue = JsonSerializer.Serialize(palette, options);
```

See [complete documents and CrystalImageLab exchange](../../../Apps/CrystalImageLab/SemanticJson.md).
