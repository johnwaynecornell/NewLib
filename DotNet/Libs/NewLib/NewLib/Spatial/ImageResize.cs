using Lightning;

namespace NewLib;

public enum ResizePlacement { Stretch, Fit, Fill }
public enum ResizeResampling { DdaNearest, Nearest, Bilinear, Area }

/// <summary>Immutable pixel-edge geometry. Fit rounds the contained raster to nearest integer
/// (midpoints away from zero); odd padding goes right/bottom. Fill crops a continuous centered source rectangle.</summary>
public readonly record struct ResizeGeometry
{
    public int SourceWidth { get; }
    public int SourceHeight { get; }
    public int Width { get; }
    public int Height { get; }
    public int Left { get; }
    public int Top { get; }
    public int ContentWidth { get; }
    public int ContentHeight { get; }
    public double SourceLeft { get; }
    public double SourceTop { get; }
    public double CropWidth { get; }
    public double CropHeight { get; }
    public ResizePlacement Placement { get; }

    public ResizeGeometry(int sourceWidth, int sourceHeight, int width, int height, ResizePlacement placement)
    {
        if (sourceWidth <= 0 || sourceHeight <= 0) throw new ArgumentOutOfRangeException(nameof(sourceWidth));
        ImageResize.ValidateDimensions(width, height);
        if (!Enum.IsDefined(placement)) throw new ArgumentOutOfRangeException(nameof(placement));
        SourceWidth = sourceWidth; SourceHeight = sourceHeight; Width = width; Height = height; Placement = placement;
        Left = Top = 0; ContentWidth = width; ContentHeight = height;
        SourceLeft = SourceTop = 0; CropWidth = sourceWidth; CropHeight = sourceHeight;
        if (placement == ResizePlacement.Fit)
        {
            double scale = Math.Min((double)width / sourceWidth, (double)height / sourceHeight);
            ContentWidth = Math.Clamp((int)Math.Round(sourceWidth * scale, MidpointRounding.AwayFromZero), 1, width);
            ContentHeight = Math.Clamp((int)Math.Round(sourceHeight * scale, MidpointRounding.AwayFromZero), 1, height);
            Left = (width - ContentWidth) / 2; Top = (height - ContentHeight) / 2;
        }
        else if (placement == ResizePlacement.Fill)
        {
            double scale = Math.Max((double)width / sourceWidth, (double)height / sourceHeight);
            CropWidth = Math.Min(sourceWidth, width / scale);
            CropHeight = Math.Min(sourceHeight, height / scale);
            SourceLeft = (sourceWidth - CropWidth) / 2; SourceTop = (sourceHeight - CropHeight) / 2;
        }
        // Avoid floating roundoff on identity in all modes.
        if (sourceWidth == width && sourceHeight == height)
        {
            CropWidth = sourceWidth; CropHeight = sourceHeight; SourceLeft = SourceTop = 0;
        }
    }

    /// <summary>Maps a content-local destination pixel center to source pixel-center coordinates.</summary>
    public (double X, double Y) SourceCenter(int x, int y) =>
        (SourceLeft + (x + .5) * CropWidth / ContentWidth - .5,
         SourceTop + (y + .5) * CropHeight / ContentHeight - .5);

    /// <summary>Source pixel-edge footprint for a content-local destination pixel.</summary>
    public (double Left, double Top, double Right, double Bottom) Coverage(int x, int y) =>
        (SourceLeft + x * CropWidth / ContentWidth, SourceTop + y * CropHeight / ContentHeight,
         SourceLeft + (x + 1d) * CropWidth / ContentWidth, SourceTop + (y + 1d) * CropHeight / ContentHeight);
}

/// <summary>Independent straight-RGBA resampling. Area uses a piecewise-constant source raster
/// on both axes, including enlargement; no implicit compositing or quantization.</summary>
public static class ImageResize
{
    public const int MaximumDimension = 32768;
    public const long MaximumPixels = 32L * 1024 * 1024;

    public static void ValidateDimensions(int width, int height)
    {
        if (width <= 0 || height <= 0 || width > MaximumDimension || height > MaximumDimension ||
            (long)width * height > MaximumPixels)
            throw new ArgumentOutOfRangeException(nameof(width), "Resize requires positive dimensions ≤ 32768 and at most 32 Mi pixels (512 MiB RGBA float).");
    }

    public static FEisel Apply(FEisel source, int width, int height, ResizePlacement placement = ResizePlacement.Stretch,
        ResizeResampling method = ResizeResampling.Bilinear, rgba_f border = default)
    {
        var pixels = SpatialSampling.Storage(source);
        var g = new ResizeGeometry(source.Width, source.Height, width, height, placement);
        if (!Enum.IsDefined(method)) throw new ArgumentOutOfRangeException(nameof(method));
        if (width == source.Width && height == source.Height) return new FEisel(source);
        var target = new FEisel(width, height);
        if (placement == ResizePlacement.Fit) target.Fill(border);
        if (method == ResizeResampling.DdaNearest && placement != ResizePlacement.Fill &&
            (long)source.Height * g.ContentHeight <= int.MaxValue &&
            (long)source.Width + g.ContentWidth <= int.MaxValue)
        {
            // Existing half-open edge-aligned DDA; Alpha:false is direct replacement.
            target.Blt(g.Left, g.Top, g.ContentWidth, g.ContentHeight, source, 0, 0, source.Width, source.Height, Alpha: false);
        }
        else if (method is ResizeResampling.Nearest or ResizeResampling.Bilinear)
        {
            SpatialTransform.ApplyRegion(source, target, g.Left, g.Top, g.ContentWidth, g.ContentHeight,
                g.SourceCenter, SpatialBoundary.Clamp, method == ResizeResampling.Nearest ? SpatialInterpolation.Nearest : SpatialInterpolation.Bilinear);
        }
        else
        {
            var output = target.m;
            _Threading.Batch.DistributeUneven((low, high, _, _) =>
            {
                for (int y = (int)low; y < high; y++)
                for (int x = 0; x < g.ContentWidth; x++)
                {
                    var c = g.Coverage(x, y);
                    int ix = Math.Clamp((int)Math.Floor(c.Left), 0, source.Width - 1);
                    int iy = Math.Clamp((int)Math.Floor(c.Top), 0, source.Height - 1);
                    if (method == ResizeResampling.DdaNearest)
                    {
                        output[g.Top + y, g.Left + x] = pixels[iy, ix];
                        continue;
                    }
                    int endX = Math.Min(source.Width, (int)Math.Ceiling(c.Right));
                    int endY = Math.Min(source.Height, (int)Math.Ceiling(c.Bottom));
                    if (endX == ix + 1 && endY == iy + 1)
                    {
                        output[g.Top + y, g.Left + x] = pixels[iy, ix];
                        continue;
                    }
                    SpatialSampling.WeightedSamples sum = default;
                    double total = 0;
                    for (int sy = iy; sy < endY; sy++)
                    {
                        double wy = Math.Min(c.Bottom, sy + 1d) - Math.Max(c.Top, sy);
                        for (int sx = ix; sx < endX; sx++)
                        {
                            double weight = wy * (Math.Min(c.Right, sx + 1d) - Math.Max(c.Left, sx));
                            total += weight;
                            sum.Add(pixels[sy, sx], weight);
                        }
                    }
                    output[g.Top + y, g.Left + x] = sum.Normalized(total);
                }
                return null;
            }, 0, g.ContentHeight, null);
        }
        return target;
    }
}
