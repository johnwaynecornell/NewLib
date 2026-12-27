using System.Diagnostics;
using CrystalSkia.net;
using Lightning;
using NewLib;
using NewLib_Skia;
using PathArtSpecimen;
using SkiaSharp;

if (args.Length is < 1 or > 4 || (args.Length == 4 && args[3] is not ("--regions" or "--detail")))
{
    Console.WriteLine("Usage: PathArtSpecimen OUTPUT_DIRECTORY [FONT_FAMILY] [WORKERS (0=serial)] [--regions|--detail]");
    return;
}
string directory = args[0];
Directory.CreateDirectory(directory);
int workers = args.Length >= 3 ? int.Parse(args[2]) : 0;
if (workers < 0 || workers > 64) throw new ArgumentOutOfRangeException(nameof(workers));
using var fallback = new CrystalFontFileFallback(
    (Environment.GetEnvironmentVariable("PATH_ART_FONT_FILES") ?? "")
        .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries));
var renderer = new AnsiSkiaRenderer
{
    FontFamily = args.Length >= 2 ? args[1] : "DejaVu Serif",
    FontFileFallback = fallback
};
var sampleFace = renderer.TypefaceForGlyph("A");
Console.WriteLine($"Typeface: {sampleFace.FamilyName} ({sampleFace.FontStyle})");
foreach (var style in new[] { (false, false), (true, false), (false, true) })
{
    var font = renderer.GetFont(sampleFace, 96, style.Item1, style.Item2);
    using var outline = font.GetGlyphPath(font.GetGlyph('A'));
    Console.WriteLine($"A: bold={style.Item1}, italic={style.Item2}, outline bounds={outline?.Bounds}, advance={font.MeasureText("A")}");
}

// Renderer owns its cached font and typeface. The caller owns each extracted path.
// Deliberately simple scalar-by-scalar placement; not text shaping.
using var lettering = new SKPath();
float pen = 25;
foreach (char c in "A O B g Q")
{
    var glyph = c.ToString();
    var face = renderer.TypefaceForGlyph(glyph);
    var font = renderer.GetFont(face, 96, false, false);
    if (font.ContainsGlyphs(glyph))
    {
        using var outline = font.GetTextPath(glyph, new SKPoint(pen, 116));
        if (outline != null) lettering.AddPath(outline);
    }
    pen += font.MeasureText(glyph);
}
if (lettering.IsEmpty) throw new InvalidOperationException("No usable font outlines found.");
using var ornament = SKPath.ParseSvgPathData(
    "M 160 18 C 190 18 193 85 224 70 C 295 35 309 96 249 125 " +
    "C 309 155 295 216 224 180 C 193 165 190 232 160 232 " +
    "C 130 232 127 165 96 180 C 25 216 11 155 71 125 " +
    "C 11 96 25 35 96 70 C 127 85 130 18 160 18 Z " +
    "M 160 80 C 185 80 202 100 202 125 C 202 150 185 170 160 170 " +
    "C 135 170 118 150 118 125 C 118 100 135 80 160 80 Z");
ornament.FillType = SKPathFillType.EvenOdd;

try
{
    if (workers > 0) _Threading.Batch.batch = new _Threading.Batch(workers);
    Render(lettering, (int)Math.Ceiling(pen + 20), 154, "lettering.png", true);
    Render(ornament, 320, 250, "ornament.png", false);
    if (args.Length == 4 && args[3]=="--regions") RegionSpecimen.Render(directory, sampleFace);
    if (args.Length == 4 && args[3]=="--detail") DetailSpecimen.Render(directory, sampleFace, ornament);
}
finally
{
    _Threading.Batch.batch?.Exit();
    _Threading.Batch.batch = null;
}

void Render(SKPath path, int width, int height, string name, bool backdrop)
{
    var watch = Stopwatch.StartNew();
    var expanded = SkiaPathAdapter.Convert(path).Expand(2);
    var expansion = watch.Elapsed;
    watch.Restart();
    var field = ArtField.Compute(path, expanded, width, height);
    var compute = watch.Elapsed;
    watch.Restart();
    var pixels = new FEisel(width, height);
    if (backdrop) pixels.Fill(new rgba_f(.035f, .025f, .08f, 1));
    field.Paint(pixels, ArtField.JewelPalette(), 18);
    var paint = watch.Elapsed;
    ArtField.SavePng(pixels, Path.Combine(directory, name));
    Console.WriteLine($"{name}: {width}x{height}, {expanded.pathIndex} segments; " +
        $"expand {expansion.TotalMilliseconds:F1} ms, field {compute.TotalMilliseconds:F1} ms, " +
        $"paint {paint.TotalMilliseconds:F1} ms ({workers} workers)");
}
