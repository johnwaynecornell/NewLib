# RGBA parameter presentation

Namespace NewLib_Crystal, assembly NewLib_Crystal.dll. Depends on CrystalSkia,
CrystalLayout, JWCEssentials and NewLib; no dependency in the other direction.

```csharp
var border = new Parameter<rgba_f>("border", new("Border", "Canvas padding",
    default, validate: c => float.IsFinite(c.r) && float.IsFinite(c.g) &&
    float.IsFinite(c.b) && float.IsFinite(c.a) ? null : "Finite channels required"));
var editors = new CrystalParameterEditors(options);
editors.Register<rgba_f>(p => new ColorParameterEditor(p, options.Renderer,
    options.CreateTextEditor, showPalette: palette.Show, style: appearance));
using var editor = editors.Create(border);
parent.Bind(editor.Host);
// ... unbind before disposal:
parent.Unbind(editor.Host.Layout);
```

ColorParameterEditor implements ICrystalParameterEditor and borrows the
parameter, renderer, text-editor factory and optional named-color callback.
It owns the nested host, fields, sliders, images and ColorChannels bridge.
ColorEditorStyle supplies the appearance; applications may omit the popup
callback (the named-color button is then disabled). SliderMode selects bounded or open presentation without writing; slider gestures use [0,1],
while text supports any finite float allowed by the parent validator. Swatches
project only for display; no working samples are clamped. Read-only parameters
can be inspected but not edited. External updates or Synchronize replace drafts.
One channel gesture proposes the whole latest rgba_f value, with normalized
values reflected back in its fields. RGB equality is local to this editor's
ColorChannels and relinking uses R; alpha is independent. External unequal RGB
withdraws equality rather than writing back during notification.

NamedColorPalette is an independent Crystal presentation over HtmlColors and
CrystalPopupHost. The owner binds/arranges it in its overlay hierarchy and calls
Show(Action<rgba_f>), Cancel() and Dispose(). The callback receives a complete
color on acceptance, never a parameter. Withdraw/cancel the popup when its
consumer presentation is removed. It accepts optional CrystalListStyle and
foreground color. The reusable component has no Ion or document policy.

ColorChannels can be used alone without Skia controls to read/write member
projections and RGB equality. Dispose to withdraw its parent subscription.
There is no independent authoritative state per channel. This is a concrete
member-projection specimen, not a general member-parameter factory.
