using NewLib;

namespace CrystalKaleidoscope;

internal sealed record MotionSettings(bool Automatic = true, float Duration = 8, float Radius = .3f,
    float RotationPerSecond = .01f)
{
    internal string? Validate() => !float.IsFinite(Duration) || Duration is < .25f or > 60 ||
        !float.IsFinite(Radius) || Radius is < 0 or > 2 ||
        !float.IsFinite(RotationPerSecond) || Math.Abs(RotationPerSecond) > .25f
        ? "Duration 0.25–60 s, radius 0–2, rotation ±0.25 turns/s." : null;
}

internal sealed class Motion
{
    private Random random;
    private Pnt from, to, dragOrigin, dragFold;
    private double elapsed, duration;
    internal Pnt Origin { get; private set; }
    internal double Rotation { get; private set; }
    internal bool Dragging { get; private set; }

    internal Motion(int seed) { random = new(seed); Reset(seed); }
    internal void Reset(int seed)
    {
        random = new(seed);
        Origin = new(.29, .39);
        Rotation = 0;
        Dragging = false;
        elapsed = duration = 0;
        from = to = Origin;
    }

    internal void Advance(double seconds, MotionSettings settings)
    {
        if (!double.IsFinite(seconds) || seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
        if (Dragging || !settings.Automatic || seconds == 0) return;
        Rotation = Optics.Mod(Rotation + settings.RotationPerSecond * seconds, 1);
        while (seconds > 0)
        {
            if (duration <= elapsed)
            {
                from = Origin;
                double theta = random.NextDouble() * Math.Tau;
                double radius = settings.Radius * (.5 + .5 * random.NextDouble());
                to = from + new Pnt(radius * Math.Cos(theta), radius * Math.Sin(theta));
                duration = settings.Duration;
                elapsed = 0;
            }
            double step = Math.Min(seconds, duration - elapsed);
            elapsed += step;
            seconds -= step;
            double t = elapsed / duration;
            double eased = t * t * (3 - 2 * t);
            Origin = from + (to - from) * eased;
        }
    }

    internal void BeginDrag(Pnt folded)
    {
        Dragging = true;
        dragOrigin = Origin;
        dragFold = folded;
    }
    internal void Drag(Pnt folded)
    {
        if (Dragging) Origin = dragOrigin + dragFold - folded;
    }
    // Optical edits/resize rebase the grab at its current screen point, not at the old transform.
    internal void Rebase(Pnt folded)
    {
        if (Dragging) BeginDrag(folded);
    }
    internal void EndDrag()
    {
        if (!Dragging) return;
        Dragging = false;
        elapsed = duration = 0;
    }
}
