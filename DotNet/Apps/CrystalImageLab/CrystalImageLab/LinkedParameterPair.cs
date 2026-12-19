using JWCEssentials.net.Binding;

namespace CrystalImageLab;

/// <summary>Application-local editor presentation policy; neither value nor semantic metadata is duplicated.
/// UI-thread only. A linked edit validates both members before writing either.</summary>
internal sealed class LinkedParameterPair : IDisposable
{
    internal IParameter First { get; }
    internal IParameter Second { get; }
    internal string Name { get; }
    internal bool IsLinked { get; private set; }
    internal event Action? LinkChanged;
    private bool writing, disposed;

    internal LinkedParameterPair(string name, IParameter first, IParameter second)
    {
        if (ReferenceEquals(first, second) || first.Meta.ValueType != second.Meta.ValueType)
            throw new ArgumentException("A link requires distinct parameters of the same type.");
        Name = name; First = first; Second = second;
        First.ValueChanged += MemberChanged;
        Second.ValueChanged += MemberChanged;
    }

    internal string? Validate(object? value)
    {
        if (First.IsReadOnly || Second.IsReadOnly) return "Both linked parameters must be writable.";
        return First.Validate(value) ?? Second.Validate(value);
    }

    internal void SetLinked(bool linked)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (linked == IsLinked) return;
        if (linked) Write(First.UntypedValue);
        IsLinked = linked;
        LinkChanged?.Invoke();
    }

    internal void Set(object? value)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!IsLinked) throw new InvalidOperationException("Parameters are independent.");
        Write(value);
    }

    private void Write(object? value)
    {
        if (Validate(value) is { } error) throw new ArgumentException(error);
        writing = true;
        try
        {
            if (!Equals(First.UntypedValue, value)) First.UntypedValue = value;
            if (!Equals(Second.UntypedValue, First.UntypedValue)) Second.UntypedValue = First.UntypedValue;
            if (!Equals(First.UntypedValue, Second.UntypedValue))
                throw new InvalidOperationException("External setters did not agree; parameters are independent.");
        }
        catch
        {
            BreakLink();
            throw;
        }
        finally { writing = false; }
    }

    private void MemberChanged(IParameter member)
    {
        if (!IsLinked || writing) return;
        // Never mutate the emitting parameter inside its ValueChanged callback.
        var other = ReferenceEquals(member, First) ? Second : First;
        object? value = member.UntypedValue;
        writing = true;
        try
        {
            if (Validate(value) is not null) { BreakLink(); return; }
            if (!Equals(other.UntypedValue, value)) other.UntypedValue = value;
            if (!Equals(value, other.UntypedValue)) BreakLink();
        }
        catch { BreakLink(); }
        finally { writing = false; }
    }

    private void BreakLink()
    {
        if (!IsLinked) return;
        IsLinked = false;
        LinkChanged?.Invoke();
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        First.ValueChanged -= MemberChanged;
        Second.ValueChanged -= MemberChanged;
        LinkChanged = null;
    }
}
