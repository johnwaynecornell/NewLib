using CrystalImageLab.Operations;
using JWCEssentials.net.Binding;
using NewLib;

namespace CrystalImageLab;

/// <summary>Proportional presentation policy for the resize dimensions, not a second value store.
/// Width is authoritative on relink/source change; either dimension leads direct edits.</summary>
internal sealed class AspectParameterPair : IDisposable
{
    private readonly ResizeOperation operation;
    private bool writing, initialized;
    internal bool IsLinked { get; private set; } = true;
    internal int SourceWidth { get; private set; } = 1;
    internal int SourceHeight { get; private set; } = 1;
    internal event Action? Changed;

    internal AspectParameterPair(ResizeOperation operation)
    {
        this.operation = operation;
        operation.Width.ValueChanged += MemberChanged;
        operation.Height.ValueChanged += MemberChanged;
    }

    private static int Round(double value) => (int)Math.Clamp(Math.Round(value, MidpointRounding.AwayFromZero), 1, int.MaxValue);
    private (int Width, int Height) Resolve(bool width, int value) => !IsLinked
        ? width ? (value, operation.Height.Value) : (operation.Width.Value, value)
        : width ? (value, Round((double)value * SourceHeight / SourceWidth))
                : (Round((double)value * SourceWidth / SourceHeight), value);

    internal string? Validate(bool width, int value)
    {
        var (w, h) = Resolve(width, value);
        return ResizeOperation.ValidateSize(w, h);
    }

    internal void Edit(bool width, int value)
    {
        var (w, h) = Resolve(width, value);
        Write(w, h);
    }

    internal void SetLinked(bool linked)
    {
        if (IsLinked == linked) return;
        if (linked) Write(operation.Width.Value, Round((double)operation.Width.Value * SourceHeight / SourceWidth));
        IsLinked = linked;
        Changed?.Invoke();
    }

    internal void SetSource(int width, int height)
    {
        if (width <= 0 || height <= 0) return;
        if (initialized && width == SourceWidth && height == SourceHeight) return;
        SourceWidth = width; SourceHeight = height;
        if (!initialized) { initialized = true; ResetSize(); }
        else if (IsLinked)
        {
            try { Edit(true, operation.Width.Value); }
            catch (ArgumentException) { IsLinked = false; }
        }
        Changed?.Invoke();
    }

    internal void ResetSize()
    {
        double scale = Math.Min(1, Math.Min((double)ImageResize.MaximumDimension / SourceWidth,
            Math.Min((double)ImageResize.MaximumDimension / SourceHeight,
                Math.Sqrt((double)ImageResize.MaximumPixels / SourceWidth / SourceHeight))));
        int w = Math.Max(1, (int)Math.Floor(SourceWidth * scale)), h = Math.Max(1, (int)Math.Floor(SourceHeight * scale));
        Write(w, h);
    }

    internal void Percentage(int percent)
    {
        if (percent <= 0) throw new ArgumentOutOfRangeException(nameof(percent));
        Write(Round(SourceWidth * (percent / 100d)), Round(SourceHeight * (percent / 100d)));
    }

    private void Write(int width, int height)
    {
        ImageResize.ValidateDimensions(width, height);
        writing = true;
        try
        {
            if (operation.Width.Value != width) operation.Width.Value = width;
            if (operation.Height.Value != height) operation.Height.Value = height;
        }
        finally { writing = false; }
    }

    private void MemberChanged(IParameter p)
    {
        if (writing || !IsLinked) return;
        bool width = ReferenceEquals(p, operation.Width);
        var (w, h) = Resolve(width, width ? operation.Width.Value : operation.Height.Value);
        if (ResizeOperation.ValidateSize(w, h) is not null)
        {
            IsLinked = false;
            Changed?.Invoke();
            return;
        }
        writing = true;
        try
        {
            if (width) operation.Height.Value = h;
            else operation.Width.Value = w;
        }
        finally { writing = false; }
    }

    public void Dispose()
    {
        operation.Width.ValueChanged -= MemberChanged;
        operation.Height.ValueChanged -= MemberChanged;
        Changed = null;
    }
}
