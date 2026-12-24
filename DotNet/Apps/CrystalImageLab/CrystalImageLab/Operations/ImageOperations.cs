using System.Globalization;
using JWCEssentials.net.Binding;
using NewLib;

namespace CrystalImageLab.Operations;

internal static class ImageOperations
{
    internal static ImageOperation[] Create() =>
        [new InvertOperation(), new GrayscaleOperation(), new SmoothOperation(), new SobelOperation(), new WeightedOperation(), new InterpolateOperation(), new CrossWaveOperation(), new ResizeOperation(), new TypesetOperation()];
}

internal sealed class InvertOperation() : ImageOperation("invert", "Invert", "Invert RGB around 1; retain straight alpha.")
{
    protected override FEisel Execute(FEisel source, OperationSnapshot values)
    {
        // FEisel.Invert uses Clear, which blends RGB on a zero target for translucent pixels.
        var result = new FEisel(source.Width, source.Height);
        result.Fill((x, y) => source.m[y, x].Invert);
        return result;
    }
}

internal sealed class GrayscaleOperation() : ImageOperation("grayscale", "Grayscale", "RGB magnitude / √3; retain alpha.")
{
    protected override FEisel Execute(FEisel source, OperationSnapshot values) => source.GreyScale();
}

internal sealed class SmoothOperation : ImageOperation
{
    internal Parameter<int> Radius { get; }
    internal SmoothOperation() : base("smooth", "Smooth", "Box average; clip the neighborhood at image edges.")
    {
        Radius = Register(new Parameter<int>("radius", new("Radius", "Box neighborhood radius", 2, "px", new(0, 16))));
    }

    protected override string Describe(OperationSnapshot values) => $"Smooth({values.Get(Radius)})";
    protected override FEisel Execute(FEisel source, OperationSnapshot values) => source.Smooth(values.Get(Radius));
}

internal enum SobelDirection { Combined, Horizontal, Vertical }

internal sealed class SobelOperation : ImageOperation
{
    internal Parameter<SobelDirection> Direction { get; }
    internal SobelOperation() : base("sobel", "Sobel", "Signed directional gradients or magnitude; opaque output.")
    {
        Direction = Register(new Parameter<SobelDirection>("direction", new("Direction", "Gradient direction or magnitude",
            SobelDirection.Combined, permittedValues: Enum.GetValues<SobelDirection>())));
    }

    protected override string Describe(OperationSnapshot values) => $"Sobel({values.Get(Direction)})";
    protected override FEisel Execute(FEisel source, OperationSnapshot values)
    {
        var result = values.Get(Direction) switch
        {
            SobelDirection.Horizontal => source.SobelHorz(),
            SobelDirection.Vertical => source.SobelVert(),
            SobelDirection.Combined => FEisel.SobelCombine(source.SobelHorz(), source.SobelVert()),
            _ => throw new InvalidOperationException("Unknown Sobel direction.")
        };
        result.Fill((x, y) =>
        {
            var pixel = result.m[y, x];
            pixel.a = 1;
            return pixel;
        });
        return result;
    }
}

internal sealed class WeightedOperation : ImageOperation
{
    internal Parameter<float> Center { get; }
    internal WeightedOperation() : base("weighted", "Weighted", "Normalized 3×3 kernel; neighbors have weight 1.")
    {
        Center = Register(new Parameter<float>("center", new("Center weight", "Weight relative to the eight neighbors",
            4f, range: new(1f, 32f), validate: v => float.IsFinite(v) ? null : "Expected a finite weight.")));
    }

    protected override string Describe(OperationSnapshot values) =>
        $"Weighted({values.Get(Center).ToString("G", CultureInfo.InvariantCulture)})";

    protected override FEisel Execute(FEisel source, OperationSnapshot values)
    {
        var result = new FEisel(source.Width, source.Height);
        var weights = new rgba_f[3, 3];
        for (int y = 0; y < 3; y++)
            for (int x = 0; x < 3; x++)
            {
                float w = x == 1 && y == 1 ? values.Get(Center) : 1;
                weights[y, x] = new(w, w, w, w);
            }
        // Point/target-oriented API normalizes without the legacy Clear blend.
        source.filter(new Filter<rgba_f> { m = weights, cx = 1, cy = 1 }, Mat2D_d.initIdentity(), result);
        return result;
    }
}

internal sealed class InterpolateOperation : ImageOperation
{
    internal Parameter<ImageDocument?> Secondary { get; }
    internal Parameter<float> Amount { get; }
    internal InterpolateOperation() : base("interpolate", "Interpolate", "Blend straight RGBA with a captured second document.")
    {
        Secondary = Register(new Parameter<ImageDocument?>("secondary", new("Second image", "Capture another open document", null)));
        Amount = Register(new Parameter<float>("amount", new("Amount", "0 = source, 1 = second image", .5f,
            range: new(0f, 1f), validate: v => float.IsFinite(v) ? null : "Expected a finite amount.")));
    }

    internal string? CheckSource(ImageDocument? source)
    {
        if (source is null) return "Open an image first.";
        if (Secondary.Value is not { } second) return "Select a second tab, then capture it with Use active.";
        if (ReferenceEquals(source, second)) return "Switch to a different source tab.";
        return source.Image.Width != second.Image.Width || source.Image.Height != second.Image.Height
            ? "Source and second image must have identical dimensions." : null;
    }

    protected override string Describe(OperationSnapshot values) =>
        $"Interpolate({values.Get(Amount).ToString("G", CultureInfo.InvariantCulture)}, {values.Get(Secondary)?.Title ?? throw new ArgumentException("Capture a second image.")})";

    protected override FEisel Execute(FEisel source, OperationSnapshot values)
    {
        var second = values.Get(Secondary)?.Image ?? throw new ArgumentException("Capture a second image.");
        if (ReferenceEquals(source, second) || source.Width != second.Width || source.Height != second.Height)
            throw new ArgumentException("Select a distinct second image with identical dimensions.");
        return source.Interpolate(second, values.Get(Amount));
    }
}
