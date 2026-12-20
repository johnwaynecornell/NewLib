using JWCEssentials.net.Binding;
using NewLib;

namespace CrystalImageLab.Operations;

internal sealed class ResizeOperation : ImageOperation
{
    internal Parameter<int> Width { get; }
    internal Parameter<int> Height { get; }
    internal Parameter<ResizePlacement> Placement { get; }
    internal Parameter<ResizeResampling> Resampling { get; }
    internal Parameter<rgba_f> BorderColor { get; }

    internal ResizeOperation() : base("resize", "Resize", "Resize the canvas; fit pads, fill crops.")
    {
        Width = Register(Dimension("width", "Width"));
        Height = Register(Dimension("height", "Height"));
        Placement = Register(new Parameter<ResizePlacement>("placement", new("Placement", "Canvas placement",
            ResizePlacement.Stretch, permittedValues: Enum.GetValues<ResizePlacement>())));
        Resampling = Register(new Parameter<ResizeResampling>("resampling", new("Resampling", "Resampling method",
            ResizeResampling.Bilinear, permittedValues: Enum.GetValues<ResizeResampling>())));
        BorderColor = Register(new Parameter<rgba_f>("border-color", new("Border color", "Uncovered fit pixels",
            default, validate: c => float.IsFinite(c.r) && float.IsFinite(c.g) && float.IsFinite(c.b) && float.IsFinite(c.a)
                ? null : "All color channels must be finite.")));
    }

    private static Parameter<int> Dimension(string id, string name) =>
        new(id, new(name, "Output canvas dimension", 1, "px", new(1, ImageResize.MaximumDimension)));

    internal string? SizeError => ValidateSize(Width.Value, Height.Value);
    internal static string? ValidateSize(int width, int height)
    {
        try { ImageResize.ValidateDimensions(width, height); return null; }
        catch (ArgumentOutOfRangeException) { return "Canvas limit: 32768 per axis, 32 Mi pixels."; }
    }

    protected override string Describe(OperationSnapshot values)
    {
        ImageResize.ValidateDimensions(values.Get(Width), values.Get(Height));
        return $"Resize({values.Get(Width)}×{values.Get(Height)}, {values.Get(Resampling)})";
    }

    protected override FEisel Execute(FEisel source, OperationSnapshot values) =>
        ImageResize.Apply(source, values.Get(Width), values.Get(Height), values.Get(Placement),
            values.Get(Resampling), values.Get(BorderColor));
}
