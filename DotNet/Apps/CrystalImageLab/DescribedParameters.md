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

OperationInspector is a separate Crystal presentation. A presentation
selection delegate can override the default editor kind for an operation
and parameter; Smooth uses IntegerStepper and Interpolate uses ActiveDocument.
Default selection chooses permitted choices, numeric text or textual input.
Adapters subscribe to ValueChanged and withdraw subscriptions on disposal;
external changes and normalized results synchronize the editor, without
rewriting valid partially typed numeric drafts unnecessarily. It discovers integer
and floating values (invariant-culture text input), permitted choices (cycle
button), bounds and units. Valid edits immediately update configuration;
invalid text leaves the last valid value in place, displays feedback and
disables Apply. Reset updates the typed values and editor drafts. Operation
choices retain their independent configurations/drafts while switching.
The UI observes explicit parameter notifications; external storage still requires Refresh.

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

Potential future ICrystalParameterEditor design: provide an adapter's
presentation/interaction, draft validation, synchronization and lifecycle;
support author-created compound adapters and factory selection without
adding presentation to semantic metadata. Linked editing might become a
reusable typed bridge over multiple parameters. Generalize only after more
consumers; do not migrate into CrystalSkia yet.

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

`ColorParameterEditor` is a nested host under the inspector's adapter. Its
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

Described parameters now live in JWCEssentials.net. CrystalTabs, CrystalSlider
and CrystalLockGlyph live in CrystalSkia.net. This application retains the
equality/proportional pairs, composite color and named-color adapters, inspector
and preview contracts. They demonstrate different relations and share validation,
source-of-truth and reentrancy principles; keep them separate until more concrete
use cases establish a common contract. A future reusable editor interface should
separate validation drafts, layout, binding, lifetime and specialized presentation
selection without depending on image-specific types.
