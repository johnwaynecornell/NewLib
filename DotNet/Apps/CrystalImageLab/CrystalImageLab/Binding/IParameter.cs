namespace JWCEssentials.net.Binding;

/// <summary>Experimental heterogeneous parameter contract; currently supplied by CrystalImageLab.</summary>
public interface IParameter
{
    string Id { get; }
    IParameterMeta Meta { get; }
    object? UntypedValue { get; set; }
    bool IsReadOnly { get; }
    string? Validate(object? value);
    event Action<IParameter>? ValueChanged;
    void Reset();
    void Refresh();
}
