# Described parameters and application presentations

The binding contracts now come from [JWCEssentials.net.Binding](https://github.com/johnwaynecornell/JWCEssentials/blob/main/docs/DescribedParameters.md).
CrystalImageLab no longer defines them locally. The following describes the
application-local operation and editor policies that remain experimental.

## Operation integration

ImageOperation registers typed parameters explicitly, and exposes them as an
ordered read-only IParameter collection. Capture validates and reads each
current value once, then returns an execution whose title and computation
use the captured values. The pilot uses scalar int, float and enum values and a document reference for
Interpolate; captures retain that reference and its read-only FEisel. Capture
is on the UI thread and execution is on a dedicated processing thread; no guarantee of an atomic cross-thread snapshot or
of synchronized arbitrary external getters is made.

OperationInspector is a separate Crystal presentation and a consumer of
[CrystalSkia's composable editor contract](https://github.com/johnwaynecornell/CrystalCatalystLibrary/blob/main/Project/CrystalCatalystLibrary.net/docs/CrystalParameterEditors.md).
A composer-owned catalog supplies standard choices and scalar text, a named
stepper for Smooth, and a parameter-specific active-document editor for
Interpolate. Its label rows own arrangement, not editing behavior. Ion control
construction is injected. Application link policies validate and assign
through CrystalParameterWritePolicy, so reusable text editors do not bypass
CrossWave equality or Resize dimension negotiation. Valid edits immediately
update configuration; invalid drafts disable Apply. Explicit synchronization
and external observed changes withdraw drafts; accepted numeric spelling is
retained until a different value is observed. Reset remains an application
command, distinct from reverting an editor draft. The operation choices retain
independent configuration/drafts while switching. External storage still
requires Parameter.Refresh.

## Linked presentations and previews

`LinkedParameterPair` is application-local presentation policy for two distinct
compatible typed parameters (checked via IParameter.Meta.ValueType). It holds
references, not a new authoritative value. The inspector registers the
CrossWave amplitude and period pairs explicitly. While linked, the X editor
is displayed for both parameters; when unlocked both original adapters are
arranged. CrystalLayoutHost expires the old arrangement and releases
inactive input targets. Adapters retain their configuration across operation
switches and unsubscribe at disposal. The lock button borrows a CrystalImage
with an owned Skia glyph, replaced/disposed when the state changes.

A linked edit validates against both parameters and checks writability before
assignment. Relinking takes the committed X value; both draft texts are reset
to committed values, even if the numerical values were already equal.
When linked, a notified external change in either member propagates to the
other member, with a reentrancy guard; it never writes back to the emitting
parameter during its ValueChanged notification. External getters must still
call Refresh. Impossible validation or incompatible external normalization
breaks the link and leaves observed values intact; arbitrary setter side
effects cannot be rolled back. A failed relink leaves the pair independent.
Defaults restores values without changing the link preference. This is editor
linking, **not image channel protection**.

`ICrystalOperationPreview` supplies a layout participant, draw action,
invalidation, aspect and disposal contract. OperationInspector acquires the
CrossWave preview on selection and unbinds/disposes it before another operation
is selected. It subscribes to committed parameter notifications and retains
the last valid immutable mathematical mapping. The preview draws a bounded
vector grid (two families of nine lines with 256 segments each) on the UI
thread. It does not read or resample the working image or touch the worker
snapshot. Operations without previews have no preview allocation.

The canonical ICrystalParameterEditor contract is now in CrystalSkia.
Linked editing and preview policies remain application-local.

## Resize: proportional and composite presentations

Resize keeps width/height as ordinary integer parameters. The application-local
`AspectParameterPair` holds only the selected source's dimensions and link state.
Equality linking (CrossWave) hides a redundant editor; proportional linking
keeps both editors visible. Each direct edit derives the other dimension from
the original source aspect, rounds nearest (ties away from zero, at least one),
and validates both the individual dimensions and combined allocation before
writing. Relinking uses width as leader. The first source initializes output to
its dimensions (scaled down to the allocation limit if necessary); later source
changes retain width and derive height if locked, or retain both if unlocked.
If that linked result is invalid the link is withdrawn without overwriting the
dimensions. Percent shortcuts calculate both values from the current source
regardless of lock state, never the prior output. Defaults restore current source
dimensions (subject to limits). Separate ordinary parameter notifications may
observe the intermediate dimension; execution snapshots are captured only after
the UI edit finishes. No transactional external setter guarantee is implied.

`ColorChannels` projects RGBA into four channel views without storing four
additional parameters. This is analogous to delegate/BoundVar channel bridges,
but the concrete adapter performs the complete composite read-modify-write in
one assignment. RGB equality links the three channels with R leading on relink;
alpha remains independent. An external unequal RGB update or colored named
preset withdraws the equality link. Each composite edit publishes at most one
parameter value notification (if changed); reset and external changes refresh
the fields/swatches. Finite floats are accepted without [0,1] constraints.
Text drafts are separate from values: invalid text disables Apply; a subsequent
composite edit/reset resynchronizes other fields. Display-only swatches and
slider projections clamp to [0,1], with the slider track grey when extended.
Dragging/clicking or arrow/Home/End key gestures explicitly assign a bounded
value; synchronization never writes back clamped data.

`ColorParameterEditor` implements ICrystalParameterEditor in NewLib_Crystal; it is a nested host under the inspector's label row. Its
swatch, text fields, sliders and lock glyph are presentation resources; none
enter the binding namespace or snapshots. A named-color chooser takes an
`Action<rgba_f>` callback, and adapts NewLib.HtmlColors to CrystalList logical
items inside CrystalPopupHost. Popup acceptance returns a complete RGBA preset
(including opaque alpha), not an individual channel. Escape or outside click
cancel, and selection/closure withdraw the overlay. No popup is mandated by
ParameterMeta, and another consumer may use the same parameter with a different
presentation. This is a practical callback seam for future editor factories,
not a generalized property-grid or color-picker API.

### Promotion status

Described parameters live in JWCEssentials.net. CrystalTabs, CrystalSlider,
CrystalLockGlyph, ICrystalParameterEditor and the standard editor/provider
offerings live in CrystalSkia.net. ColorParameterEditor, ColorChannels and
NamedColorPalette now live in NewLib_Crystal. Ion supplies styling and owns the
popup lifecycle. The equality/proportional pairs, active-document selection,
inspector layout and operation previews remain application-local. Future
member projection and factory designs should keep whole-value validation and
notification semantics, avoiding independently stored child values.

Typeset uses a canonical `Parameter<PaletteDefinition>` and the reusable
[CrystalPaletteEditor](../../Libs/NewLib/NewLib_Crystal/PaletteDefinitions.md)
registered in the composer-owned catalog. Its entire immutable palette is
authoritative; selection and drafts are local presentation state. The
artwork layout and processing snapshots remain application-specific.
