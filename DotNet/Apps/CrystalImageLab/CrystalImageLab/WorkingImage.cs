using NewLib;
using NewLib_Skia;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Application I/O policy: straight-alpha, sRGB working samples in FEisel.</summary>
internal static class WorkingImage
{
    internal static FEisel Open(string path)
    {
        using var stream = File.OpenRead(path);
        using var codec = SKCodec.Create(stream) ?? throw new IOException("Unsupported or invalid image.");
        int width = codec.Info.Width, height = codec.Info.Height;
        // PixData lengths and Skia row strides are currently signed 32-bit values.
        if (width <= 0 || height <= 0 || (long)width * height > int.MaxValue / 16)
            throw new IOException("Image dimensions exceed the working buffer limit.");
        var image = new FEisel(width, height);
        using var srgb = SKColorSpace.CreateSrgb();
        var info = new SKImageInfo(width, height, SKColorType.RgbaF32, SKAlphaType.Unpremul, srgb);
        // SkCodec does not support direct RgbaF32 decoding for all formats (including PNG).
        // Request straight 16-bit RGBA first, then half-float or 8-bit as supported,
        // and expand into the leased FEisel using Skia's pixel conversion.
        using var decoded = Decode(codec, width, height, srgb);
        using var pixmap = decoded.PeekPixels();
        PixDataEisel.WithPixDataView(image, pixels =>
        {
            if (!pixmap.ReadPixels(info, pixels.pix_data, info.RowBytes))
                throw new IOException("Could not convert decoded pixels to floating-point RGBA.");
        });
        return image;
    }

    private static SKBitmap Decode(SKCodec codec, int width, int height, SKColorSpace srgb)
    {
        foreach (var colorType in new[] { SKColorType.Rgba16161616, SKColorType.RgbaF16, SKColorType.Rgba8888 })
        {
            var info = new SKImageInfo(width, height, colorType, SKAlphaType.Unpremul, srgb);
            var bitmap = new SKBitmap(info);
            var result = codec.GetPixels(info, bitmap.GetPixels());
            if (result == SKCodecResult.Success) return bitmap;
            bitmap.Dispose();
            if (result != SKCodecResult.InvalidConversion)
                throw new IOException($"Image decoding failed: {result}.");
        }
        throw new IOException("The image decoder cannot produce straight RGBA pixels.");
    }

    internal static void Draw(SKCanvas canvas, FEisel image, SKRect destination)
    {
        PixDataEisel.WithBitmapView(image, bitmap =>
            canvas.DrawBitmap(bitmap, destination), SKAlphaType.Unpremul);
    }

    internal static SKRect Fit(SKRect area, int width, int height)
    {
        if (area.Width <= 0 || area.Height <= 0 || width <= 0 || height <= 0)
            return SKRect.Empty;
        float scale = Math.Min(area.Width / width, area.Height / height);
        float w = width * scale, h = height * scale;
        return SKRect.Create(area.MidX - w / 2, area.MidY - h / 2, w, h);
    }

    // Explicit export boundary: never change or clamp the authoritative FEisel.
    // PNG in this first application is 8-bit straight RGBA, with sRGB interpretation.
    internal static void SavePng(FEisel image, string path)
    {
        if (!string.Equals(Path.GetExtension(path), ".png", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Use a .png output path.");
        string destination = Path.GetFullPath(path);
        if (Path.Exists(destination))
            throw new IOException("Destination already exists. Choose a new output path.");

        var export = new BEisel(image.Width, image.Height);
        for (int y = 0; y < image.Height; y++)
        for (int x = 0; x < image.Width; x++)
        {
            var p = image.m[y, x];
            export.m[y, x] = new rgba_b(Byte(p.r), Byte(p.g), Byte(p.b), Byte(p.a));
        }

        // Stage in the same directory; publish only a complete PNG and never overwrite.
        string temporary = Path.Combine(Path.GetDirectoryName(destination)!, $".ion-{Guid.NewGuid():N}.tmp");
        // CreateNew establishes ownership before the cleanup scope begins.
        var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (stream)
            {
                PixDataEisel.WithBitmapView(export, bitmap =>
                {
                    if (!bitmap.Encode(stream, SKEncodedImageFormat.Png, 100))
                        throw new IOException("PNG encoding failed.");
                }, SKAlphaType.Unpremul);
            }

            // The preflight check is only for UX: another writer may create the
            // destination during encoding. The move must refuse that too.
            try
            {
                File.Move(temporary, destination, overwrite: false);
            }
            catch (IOException e) when (Path.Exists(destination))
            {
                throw new IOException("Destination already exists. Choose a new output path.", e);
            }
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    private static byte Byte(float value) =>
        float.IsNaN(value) ? (byte)0 : (byte)MathF.Round(Math.Clamp(value, 0, 1) * 255);
}
