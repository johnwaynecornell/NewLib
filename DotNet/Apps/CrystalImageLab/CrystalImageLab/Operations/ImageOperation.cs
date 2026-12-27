using JWCEssentials.net.Binding;
using NewLib;

namespace CrystalImageLab.Operations;

/// <summary>Configuration is mutable; execution consumes one validated snapshot on the caller thread.</summary>
internal abstract class ImageOperation(string id, string name, string description)
{
    private readonly List<IParameter> parameters = [];
    internal string Id { get; } = id;
    internal string Name { get; } = name;
    internal string Description { get; } = description;
    internal IReadOnlyList<IParameter> Parameters => parameters.AsReadOnly();

    protected Parameter<T> Register<T>(Parameter<T> parameter)
    {
        if (parameters.Any(p => p.Id == parameter.Id)) throw new ArgumentException("Duplicate parameter identity.");
        parameters.Add(parameter);
        return parameter;
    }

    internal OperationExecution Capture()
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var p in parameters)
        {
            object? value = p.UntypedValue;
            if (p.Validate(value) is { } error) throw new ArgumentException($"{p.Meta.Name}: {error}");
            values.Add(p.Id, value);
        }
        var snapshot = new OperationSnapshot(values);
        return new(Describe(snapshot), source => Execute(source, snapshot), CompletedDiagnostics);
    }

    protected virtual TypographyDiagnostics? CompletedDiagnostics() => null;
    protected virtual string Describe(OperationSnapshot values) => Name;
    protected abstract FEisel Execute(FEisel source, OperationSnapshot values);
}

internal sealed class OperationSnapshot(Dictionary<string, object?> values)
{
    private readonly Dictionary<string, object?> captured = new(values, StringComparer.Ordinal);
    internal T Get<T>(Parameter<T> parameter) => (T)captured[parameter.Id]!;
}

internal sealed class OperationExecution(string title, Func<FEisel, FEisel> execute, Func<TypographyDiagnostics?>? diagnostics = null)
{
    internal string Title { get; } = title;
    internal TypographyDiagnostics? Diagnostics => diagnostics?.Invoke();
    internal FEisel Apply(FEisel source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var result = execute(source);
        if (ReferenceEquals(source, result) || ReferenceEquals(source.m, result.m))
            throw new InvalidOperationException("Operation must produce independent image storage.");
        return result;
    }
}
