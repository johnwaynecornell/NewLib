using NewLib;

namespace CrystalKaleidoscope;

// Angles are turns in artist configuration, radians only inside the mapping.
// Screen and source both use +X right and +Y down (clockwise positive).
internal sealed record OpticalSettings(int MirrorPairs = 6, float Magnification = .78f,
    float ApertureTurns = 0, float SourceTurns = .08f)
{
    internal int Sectors => MirrorPairs * 2;
    internal double SectorAngle => Math.Tau / Sectors;
    internal string? Validate() =>
        MirrorPairs is < 1 or > 16 ? "Mirror pairs: 1–16." :
        !float.IsFinite(Magnification) || Magnification is < .25f or > 5 ? "Magnification: 0.25–5." :
        !float.IsFinite(ApertureTurns) || !float.IsFinite(SourceTurns) ? "Angles must be finite." : null;
}

internal static class Optics
{
    internal static double Mod(double x, double period)
    {
        double r = x % period;
        return r < 0 ? r + period : r;
    }

    internal static Pnt Wrap(Pnt p) => new(Mod(p.X, 1), Mod(p.Y, 1));

    // Destination in tile widths at unit magnification. Fold into one canonical
    // sector before rotating into source coordinates. The origin maps to zero.
    internal static Pnt Fold(Pnt destination, OpticalSettings settings, double rotationTurns = 0)
    {
        if (settings.Validate() is { } error) throw new ArgumentException(error);
        if (destination.X == 0 && destination.Y == 0) return default;
        double sector = settings.SectorAngle;
        double angle = Mod(destination.Th - Math.Tau * Mod(settings.ApertureTurns, 1), 2 * sector);
        if (angle > sector) angle = 2 * sector - angle;
        angle += Math.Tau * Mod(settings.SourceTurns + rotationTurns, 1);
        double radius = destination.d / settings.Magnification;
        return new(radius * Math.Cos(angle), radius * Math.Sin(angle));
    }

    internal static Pnt Sample(Pnt destination, Pnt origin, OpticalSettings settings, double rotationTurns = 0) =>
        Wrap(origin + Fold(destination, settings, rotationTurns));

    // Exact inverse of each branch of Fold, prior to the source rotation.
    internal static (double RotationRadians, bool Reflected) Sector(OpticalSettings s, int index) =>
        (Math.Tau * Mod(s.ApertureTurns, 1) + (index + (index % 2)) * s.SectorAngle, index % 2 != 0);
}
