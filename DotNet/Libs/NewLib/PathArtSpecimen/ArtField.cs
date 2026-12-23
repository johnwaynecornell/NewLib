using NewLib;
using NewLib_Skia;
using SkiaSharp;

namespace PathArtSpecimen;

/// <summary>Example, not a general treatment API. Distance and fill classification
/// are independent of palette choices; samples lie at integer coordinates.</summary>
public sealed record ArtField(PathAdapter.dpdata[,] Distances, bool[,] Inside)
{
    public static ArtField Compute(SKPath path, PathAdapter expanded, int width, int height)
    {
        if (!expanded.IsExpanded) throw new ArgumentException("Call Expand(detail) and supply the returned PathAdapter.", nameof(expanded));
        if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        var distances = expanded.Compute(width, height);
        var inside = new bool[height, width];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
            inside[y, x] = path.Contains(x, y);
        return new(distances, inside);
    }

    /// <summary>Palette domain [-1,1]: negative interior, positive exterior.
    /// The supplied background is modified with straight-alpha source-over.</summary>
    public void Paint(FEisel background, Palette palette, double extent)
    {
        if (!double.IsFinite(extent) || extent <= 0)
            throw new ArgumentOutOfRangeException(nameof(extent));
        if (background.Width != Distances.GetLength(1) || background.Height != Distances.GetLength(0))
            throw new ArgumentException("Image dimensions must match field.");
        for (int y = 0; y < background.Height; y++)
        for (int x = 0; x < background.Width; x++)
        {
            var d = Distances[y, x];
            if (d.i < 0) continue;
            double normalized = Math.Clamp(Math.Abs(d.mv) / extent, 0, 1);
            var c = palette[Inside[y, x] ? -normalized : normalized];
            var dst = background.m[y, x];
            double remaining = dst.a * (1 - c.a);
            double alpha = c.a + remaining;
            if (c.a == 0) continue;
            background.m[y, x] = alpha == 0 ? default :
                new rgba_f((float)((c.r * c.a + dst.r * remaining) / alpha),
                    (float)((c.g * c.a + dst.g * remaining) / alpha),
                    (float)((c.b * c.a + dst.b * remaining) / alpha), (float)alpha);
        }
    }

    public static Palette JewelPalette()
    {
        var p = new Palette();
        p.Add(-1, new rgba_d(.13, .05, .32, 1));
        p.Add(-.65, new rgba_d(.34, .11, .68, 1));
        p.Add(-.3, new rgba_d(.12, .64, .75, 1));
        p.Add(-.08, new rgba_d(.95, .65, .35, 1));
        p.Add(0, new rgba_d(1, .95, .72, 1));
        p.Add(.13, new rgba_d(.32, .85, .75, .9));
        p.Add(.35, new rgba_d(.21, .39, .77, .5));
        p.Add(.7, new rgba_d(.26, .13, .48, .16));
        p.Add(1, new rgba_d(.26, .13, .48, 0));
        p.Sort();
        return p;
    }

    public static void SavePng(FEisel source, string destination)
    {
        using var bitmap = new SKBitmap(new SKImageInfo(source.Width, source.Height,
            SKColorType.Rgba8888, SKAlphaType.Unpremul));
        for (int y = 0; y < source.Height; y++)
        for (int x = 0; x < source.Width; x++)
        {
            var p = source.m[y, x];
            bitmap.SetPixel(x, y, new SKColor(Byte(p.r), Byte(p.g), Byte(p.b), Byte(p.a)));
        }
        using var encoded = bitmap.Encode(SKEncodedImageFormat.Png, 100)
            ?? throw new IOException("Could not encode PNG.");
        using var stream = new FileStream(destination, FileMode.CreateNew);
        encoded.SaveTo(stream);
        static byte Byte(float v) => (byte)Math.Round(Math.Clamp(v, 0, 1) * 255);
    }
}
