using JWCEssentials.net.Binding;
using NewLib;

namespace CrystalKaleidoscope;

internal enum ShapeKind { Mixed, Petals, Stars, Polygons, Crescents, Curves, Rings }
internal enum Treatment { Mixed, Filled, Outline, FilledOutline, Contours, RadialStripes, LinearStripes }
internal enum Palette { Jewel, Ember, Botanical, Moonlight, Custom }
internal sealed record ShapeSettings(ShapeKind Kind = ShapeKind.Mixed, int Population = 46, float Size = .21f);
internal sealed record PatternSettings(Treatment Treatment = Treatment.Mixed, int Density = 9, float Outline = .018f);
internal sealed record LifecycleSettings(float Birth = 2, float Residence = 15, float Decay = 5);
internal sealed record ColorSettings(bool Enabled = false, float Hue = 0, float Saturation = 1);

internal sealed class StudioSettings
{
    internal readonly Parameter<OpticalSettings> Optics = new("optics", new("Optics", "Alternating radial mirrors", new(), validate: s => s is null ? "Settings required." : s.Validate()));
    internal readonly Parameter<MotionSettings> Motion = new("motion", new("Motion", "Source glide", new(), validate: s => s is null ? "Settings required." : s.Validate()));
    internal readonly Parameter<ShapeSettings> Shapes = new("shapes", new("Shapes", "Procedural forms", new(),
        validate: s => s is not null && Enum.IsDefined(s.Kind) && s.Population is >= 8 and <= 96 && float.IsFinite(s.Size) && s.Size is >= .04f and <= .48f ? null : "Invalid shape settings."));
    internal readonly Parameter<PatternSettings> Patterns = new("patterns", new("Patterns", "Shape treatments", new(),
        validate: s => s is not null && Enum.IsDefined(s.Treatment) && s.Density is >= 2 and <= 24 && float.IsFinite(s.Outline) && s.Outline is >= .004f and <= .08f ? null : "Invalid pattern settings."));
    internal readonly Parameter<LifecycleSettings> Life = new("life", new("Lifecycle", "Birth, residence, decay (seconds)", new(),
        validate: s => s is not null && Good(s.Birth) && Good(s.Residence) && Good(s.Decay) ? null : "Each lifetime stage: 0.25–60 seconds."));
    internal readonly Parameter<Palette> Palette = new("palette", new("Palette", "Artwork palette", CrystalKaleidoscope.Palette.Jewel, validate: p => Enum.IsDefined(p) ? null : "Unknown palette."));
    internal readonly Parameter<rgba_f> Custom = new("custom", new("Custom tint", "Custom palette base", new(.9f,.28f,.62f,1),
        validate: Finite));
    internal readonly Parameter<rgba_f> Multiplier = new("rgb", new("RGB multiplier", "Global presentation only; alpha ignored", new(1,1,1,1),
        validate: c => Finite(c) ?? (c.r is >= 0 and <= 4 && c.g is >= 0 and <= 4 && c.b is >= 0 and <= 4 ? null : "RGB multipliers: 0–4.")));
    internal readonly Parameter<ColorSettings> Color = new("color", new("Global color", "Non-destructive output adjustment", new(),
        validate: s => s is not null && float.IsFinite(s.Hue) && float.IsFinite(s.Saturation) && s.Saturation is >= 0 and <= 2 ? null : "Invalid color adjustment."));
    internal readonly Parameter<int> Seed = new("seed", new("Seed", "Deterministic composition", 2026, range: new(0, int.MaxValue)));

    private static bool Good(float v) => float.IsFinite(v) && v is >= .25f and <= 60;
    private static string? Finite(rgba_f c) => float.IsFinite(c.r) && float.IsFinite(c.g) && float.IsFinite(c.b) && float.IsFinite(c.a) ? null : "Finite channels required.";
}
