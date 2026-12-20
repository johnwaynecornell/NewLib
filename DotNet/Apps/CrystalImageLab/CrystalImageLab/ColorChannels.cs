using JWCEssentials.net.Binding;
using NewLib;

namespace CrystalImageLab;

/// <summary>Channels are projections of one composite parameter; one assignment per gesture.
/// External unequal RGB changes withdraw a link rather than reenter its notification.</summary>
internal sealed class ColorChannels : IDisposable
{
    private readonly Parameter<rgba_f> parameter;
    private bool writing;
    internal bool Linked { get; private set; }
    internal event Action? Changed;
    internal rgba_f Value => parameter.Value;

    internal ColorChannels(Parameter<rgba_f> parameter)
    {
        this.parameter = parameter;
        parameter.ValueChanged += ExternalChange;
    }

    internal float Get(int channel) => channel switch
    {
        0 => Value.r, 1 => Value.g, 2 => Value.b, 3 => Value.a, _ => throw new ArgumentOutOfRangeException(nameof(channel))
    };

    internal void Set(int channel, float value)
    {
        if ((uint)channel >= 4) throw new ArgumentOutOfRangeException(nameof(channel));
        if (!float.IsFinite(value)) throw new ArgumentException("Expected finite color channel.");
        var c = Value;
        if (Linked && channel < 3) c.r = c.g = c.b = value;
        else switch (channel)
        {
            case 0: c.r = value; break;
            case 1: c.g = value; break;
            case 2: c.b = value; break;
            case 3: c.a = value; break;
            default: throw new ArgumentOutOfRangeException(nameof(channel));
        }
        Write(c);
    }

    internal void SetLinked(bool value)
    {
        if (value == Linked) return;
        if (value)
        {
            var c = Value;
            c.g = c.b = c.r;
            Write(c);
        }
        Linked = value && IsGrey(Value);
        Changed?.Invoke();
    }

    // Named colors are complete RGBA presets. A non-grey preset withdraws RGB equality.
    internal void SetColor(rgba_f color) => Write(color);

    private void Write(rgba_f color)
    {
        writing = true;
        try { parameter.Value = color; }
        finally { writing = false; }
        if (Linked && !IsGrey(Value)) { Linked = false; Changed?.Invoke(); }
    }

    private void ExternalChange(IParameter _)
    {
        var c = Value;
        if (!writing && Linked && !IsGrey(c)) Linked = false;
        Changed?.Invoke();
    }

    private static bool IsGrey(rgba_f c) => c.r == c.g && c.r == c.b;

    public void Dispose()
    {
        parameter.ValueChanged -= ExternalChange;
        Changed = null;
    }
}
