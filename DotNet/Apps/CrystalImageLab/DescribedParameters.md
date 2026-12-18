# Experimental described parameters

The four types in CrystalImageLab/Binding intentionally use
`JWCEssentials.net.Binding`. They are **application-local experimental
implementations**; JWCEssentials is unchanged. They consume its existing
`BoundVar<T>` and have no dependence on graphics, image processing, or UI.

## Contract and rationale

A parameter specializes BoundVar via its virtual Value property. It retains
typed storage, Getter and Setter, and can be used through a BoundVar reference.
Id is stable and author-supplied; it is not the display name. IDs must be
unique within an operation or other consumer's collection.

- `Parameter<T>`: typed value, typed Meta, Reset, Refresh, ValueChanged.
- `IParameter`: heterogeneous boxed access (UntypedValue), Validate,
  metadata, read-only state, and the same lifecycle methods.
- `ParameterMeta<T>`: immutable semantic description, typed default, optional
  inclusive ParameterRange<T>, permitted values and validator returning an
  error or null. Range uses Comparer<T>.Default or a supplied comparer;
  permitted values use EqualityComparer<T>.Default. The permitted list is
  copied, not a live view. The default must satisfy all constraints.
- `IParameterMeta`: non-generic view of the same metadata, including ValueType
  and boxed range/choices/default. Editors choose how to present the data.

No parsing, display format, slider, control layout or color is specified by
metadata. The consumer owns those decisions. These contracts are intentionally
small and not a reactive graph, a serialization format or a symbolic system.

## Examples

```csharp
using JWCEssentials.net.Binding;

var radius = new Parameter<int>("radius",
    new ParameterMeta<int>("Radius", "Box neighborhood radius", 2,
        units: "px", range: new ParameterRange<int>(0, 16)));
radius.ValueChanged += p => Console.WriteLine(p.UntypedValue);
radius.Value = 5;
radius.Reset();

int external = 3;
var bound = new Parameter<int>("amount",
    new ParameterMeta<int>("Amount", "Bounded amount", 4, range: new(0, 10)),
    getter: () => external,
    setter: value => external = Math.Min(value, 8));
bound.Value = 10; // Observable result is 8.
external = 7;
bound.Refresh(); // Detect external change without writing back.

IParameter[] parameters = [radius, bound];
foreach (var p in parameters)
    Console.WriteLine($"{p.Id}: {p.Meta.Name} = {p.UntypedValue}");
```

## Binding and observation policy

| Situation | Behavior |
| --- | --- |
| No getter or setter | Initialize local storage to validated metadata default. |
| Getter only | Read external state; assignment/reset are rejected as read-only. This is intentionally stricter than base BoundVar, whose local write would be hidden by the getter. |
| Setter only | Initialize local storage to default without invoking setter; after successful write, the requested value is the observable local value (normalization cannot be observed without a getter). |
| Getter + setter | Constructor reads getter without invoking setter. Validate candidate before setter, then read getter to observe actual result, including normalization or rejection. |
| Unchanged result | No ValueChanged event, even if setter was invoked. |
| Direct external change | Getter returns current value; ordinary reads do not consume notification. Explicit Refresh compares to the last observed value, raises only on difference, never writes back. |
| Invalid assignment | Throws ArgumentException before invoking setter. The non-generic contract accepts the actual type (or null where legal), no string/number/enum coercion. Validate provides a nonmutating error query. |
| Invalid external value | Exposed as-is; Refresh reports changes even when invalid. Validate can diagnose it. If assignment produces invalid external state, observe/notify the actual value and then throw InvalidOperationException. The parameter cannot undo external effects. |
| Setter/getter exception | Propagates. No guaranteed rollback; Refresh can observe later changes. |
| Reset | Ordinary validated assignment of metadata default, subject to setter normalization/read-only rules. |

The notification baseline is the initial observed value and the last
successfully observed assignment or Refresh, compared using
EqualityComparer<T>.Default. Updating the observation baseline precedes event
invocation. Mutation/reset/refresh of the same parameter from a setter,
validator or notification handler is rejected while an assignment or refresh
is active; reading is allowed. Exceptions from subscribers propagate after
the value has changed. User-supplied delegates should be well-behaved and
nonrecursive. There is no polling or cross-thread synchronization.

BoundVar's inherited mutable Getter/Setter are retained for compatibility.
A consumer rebinding them should explicitly Refresh; do not rebind during a
setter/notification. The ordinary BoundVar implementation remains unchanged.
For reference-valued parameters, metadata and snapshots are shallow; use
immutable values or define consumer-specific copying/ownership.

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

## Future migration

Keep experimenting in CrystalImageLab before promoting the contracts. When
JWCEssentials adopts them, remove these application-local definitions in the
same dependency update; otherwise the identical namespaces/types would
conflict. Consider typed change event convenience, observation adapters,
nullable/reference values, custom comparers and richer editors only as real
consumers demand. No metadata subclass hierarchy or universal editor library
is required here.
