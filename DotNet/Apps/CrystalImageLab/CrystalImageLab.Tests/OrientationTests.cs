using NewLib;
using SkiaSharp;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class OrientationTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "CrystalImageLab-orientation-" + Guid.NewGuid().ToString("N"));

    public OrientationTests() => Directory.CreateDirectory(folder);
    public void Dispose() => Directory.Delete(folder, recursive: true);

    // Lossless 3×2 RGBA WebP, encoded rows ABC / DEF, with an EXIF orientation
    // SHORT (big-endian TIFF IFD0 tag 0x0112) initially set to 1 at bytes 140–141.
    // Only that value changes between fixtures; compressed image data is identical.
    private const string Fixture = "UklGRowAAABXRUJQVlA4WAoAAAAYAAAAAgAAAQAAVlA4TEsAAAAvAkAAEC+gpm0k5sp288Np9B8iQQAJRaRRDrHBDpMFmFzTmEH+XwiRBEGQbaM+lJnsKjeJfxbgavav1c6EQrYR4NTuITiyi+h/rA8ARVhJRhoAAABNTQAqAAAACAABARIAAwAAAAEAAQAAAAAAAA==";

    private static rgba_f Rgba(int r, int g, int b, int a) => new(r / 255f, g / 255f, b / 255f, a / 255f);
    private static readonly rgba_f[] Samples =
    {
        Rgba(241, 17, 80, 255), Rgba(20, 210, 50, 64), Rgba(80, 40, 250, 128),
        Rgba(255, 200, 45, 192), Rgba(25, 100, 200, 32), Rgba(100, 20, 60, 224)
    };

    public static TheoryData<SKEncodedOrigin, int, int, string> Orientations => new()
    {
        { SKEncodedOrigin.TopLeft,     3, 2, "ABCDEF" },
        { SKEncodedOrigin.TopRight,    3, 2, "CBAFED" },
        { SKEncodedOrigin.BottomRight, 3, 2, "FEDCBA" },
        { SKEncodedOrigin.BottomLeft,  3, 2, "DEFABC" },
        { SKEncodedOrigin.LeftTop,     2, 3, "ADBECF" },
        { SKEncodedOrigin.RightTop,    2, 3, "DAEBFC" },
        { SKEncodedOrigin.RightBottom, 2, 3, "FCEBDA" },
        { SKEncodedOrigin.LeftBottom,  2, 3, "CFBEAD" }
    };

    [Theory]
    [MemberData(nameof(Orientations))]
    public void ImportAndExportHonorEncodedOrientation(SKEncodedOrigin origin, int width, int height, string order)
    {
        byte[] bytes = Convert.FromBase64String(Fixture);
        bytes[141] = (byte)origin;
        string input = Path.Combine(folder, "oriented.webp");
        File.WriteAllBytes(input, bytes);
        using (var stream = File.OpenRead(input))
        using (var codec = SKCodec.Create(stream))
        {
            Assert.NotNull(codec);
            Assert.Equal(origin, codec!.EncodedOrigin);
            Assert.Equal(3, codec.Info.Width);
            Assert.Equal(2, codec.Info.Height);
        }

        var image = WorkingImage.Open(input);
        AssertPixels(image, width, height, order);
        // No open file handles or pixel leases should remain after import.
        File.Delete(input);
        Assert.Equal(0, image.LockCount);

        string output = Path.Combine(folder, "normalized.png");
        WorkingImage.SavePng(image, output);
        using (var stream = File.OpenRead(output))
        using (var codec = SKCodec.Create(stream))
        {
            Assert.NotNull(codec);
            Assert.Equal(SKEncodedOrigin.TopLeft, codec!.EncodedOrigin);
            Assert.Equal(width, codec.Info.Width);
            Assert.Equal(height, codec.Info.Height);
        }
        AssertPixels(WorkingImage.Open(output), width, height, order);
        AssertPixels(image, width, height, order);
        Assert.Equal(0, image.LockCount);
    }

    [Fact]
    public void JpegExifRotationMatchesTheSameUnorientedDecode()
    {
        using var bitmap = new SKBitmap(new SKImageInfo(3, 2, SKColorType.Rgba8888, SKAlphaType.Opaque));
        for (int i = 0; i < Samples.Length; i++)
        {
            var p = Samples[i];
            bitmap.SetPixel(i % 3, i / 3, new SKColor((byte)MathF.Round(p.r * 255),
                (byte)MathF.Round(p.g * 255), (byte)MathF.Round(p.b * 255)));
        }
        using var data = bitmap.Encode(SKEncodedImageFormat.Jpeg, 100);
        byte[] jpeg = data.ToArray();
        string rawPath = Path.Combine(folder, "raw.jpg");
        File.WriteAllBytes(rawPath, jpeg);
        var raw = WorkingImage.Open(rawPath);
        Assert.Equal(3, raw.Width);
        Assert.Equal(2, raw.Height);

        // Insert an APP1 EXIF segment immediately after the JPEG SOI marker.
        // Reuse the fixture's TIFF IFD and set its orientation to 6 (RightTop).
        byte[] tiff = Convert.FromBase64String(Fixture)[122..];
        tiff[19] = (byte)SKEncodedOrigin.RightTop;
        byte[] header = { 0xff, 0xe1, 0, (byte)(2 + 6 + tiff.Length), 0x45, 0x78, 0x69, 0x66, 0, 0 };
        string orientedPath = Path.Combine(folder, "rotated.jpg");
        File.WriteAllBytes(orientedPath, jpeg[..2].Concat(header).Concat(tiff).Concat(jpeg[2..]).ToArray());
        var oriented = WorkingImage.Open(orientedPath);
        Assert.Equal(2, oriented.Width);
        Assert.Equal(3, oriented.Height);
        const string order = "DAEBFC";
        for (int i = 0; i < order.Length; i++)
        {
            int source = order[i] - 'A';
            Assert.Equal(raw.m[source / 3, source % 3], oriented.m[i / 2, i % 2]);
        }
    }

    [Theory]
    [MemberData(nameof(Orientations))]
    public void RearrangementPreservesUnrestrictedFloatSamples(SKEncodedOrigin origin, int width, int height, string order)
    {
        var encoded = new FEisel(3, 2);
        var samples = Enumerable.Range(0, 6)
            .Select(i => new rgba_f(1.1234567f + i, -.23456789f - i, .12345678f * i, .125f * i)).ToArray();
        for (int i = 0; i < samples.Length; i++)
            encoded.m[i / 3, i % 3] = samples[i];

        var normalized = WorkingImage.NormalizeOrientation(encoded, origin);
        Assert.Equal(width, normalized.Width);
        Assert.Equal(height, normalized.Height);
        if (origin == SKEncodedOrigin.TopLeft) Assert.Same(encoded, normalized);
        else Assert.NotSame(encoded, normalized);
        for (int i = 0; i < order.Length; i++)
        {
            Assert.Equal(samples[order[i] - 'A'], normalized.m[i / width, i % width]);
            Assert.Equal(samples[i], encoded.m[i / 3, i % 3]);
        }
        Assert.Equal(0, encoded.LockCount);
        Assert.Equal(0, normalized.LockCount);
    }

    private static void AssertPixels(FEisel image, int width, int height, string order)
    {
        Assert.Equal(width, image.Width);
        Assert.Equal(height, image.Height);
        Assert.Equal("rgba:float32", image.PixelFormat);
        for (int i = 0; i < order.Length; i++)
        {
            var expected = Samples[order[i] - 'A'];
            var actual = image.m[i / width, i % width];
            Assert.InRange(Math.Abs(expected.r - actual.r), 0, .003f);
            Assert.InRange(Math.Abs(expected.g - actual.g), 0, .003f);
            Assert.InRange(Math.Abs(expected.b - actual.b), 0, .003f);
            Assert.InRange(Math.Abs(expected.a - actual.a), 0, .003f);
        }
    }
}
