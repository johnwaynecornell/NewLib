using NewLib;
using SkiaSharp;

namespace CrystalKaleidoscope;

internal sealed record ShapeInstance(double X, double Y, float Scale, float Angle, ShapeKind Kind,
    Treatment Treatment, int ColorIndex, double Born, LifecycleSettings Life)
{
    internal double End => Born + Life.Birth + Life.Residence + Life.Decay;
    internal float Opacity(double time)
    {
        double age = time - Born;
        if (age <= 0 || time >= End) return 0;
        if (age < Life.Birth) return Ease(age / Life.Birth);
        if (age <= Life.Birth + Life.Residence) return 1;
        return Ease((End - time) / Life.Decay);
    }
    private static float Ease(double t) => (float)(t * t * (3 - 2 * t));
}

internal sealed class SourceScene
{
    private Random random = new(0);
    private readonly List<ShapeInstance> shapes = [];
    internal IReadOnlyList<ShapeInstance> Shapes => shapes;
    internal double Time { get; private set; }

    internal void Regenerate(int seed, ShapeSettings settings, LifecycleSettings life)
    {
        random = new(seed);
        Time = 0;
        shapes.Clear();
        for (int i = 0; i < settings.Population; i++)
        {
            // Most initial forms are already resident; a few gently emerge or decay.
            double age = life.Birth + random.NextDouble() * (life.Residence + life.Decay * .5);
            shapes.Add(Create(-age, life));
        }
    }
    internal void Advance(double seconds, ShapeSettings settings, LifecycleSettings life)
    {
        if (!double.IsFinite(seconds) || seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
        while (shapes.Count > settings.Population) shapes.RemoveAt(shapes.Count - 1);
        while (shapes.Count < settings.Population) shapes.Add(Create(Time, life));
        double target = Time + seconds;
        // Event order is chronological, not dependent on how a frame was subdivided.
        while (true)
        {
            int next = -1;
            double end = double.PositiveInfinity;
            for (int i = 0; i < shapes.Count; i++)
                if (shapes[i].End < end) { next = i; end = shapes[i].End; }
            if (next < 0 || end > target) break;
            shapes[next] = Create(end, life);
        }
        Time = target;
    }
    private ShapeInstance Create(double birth, LifecycleSettings life) =>
        new(random.NextDouble(), random.NextDouble(), (float)(.45 + random.NextDouble() * .95),
            (float)(random.NextDouble() * 360), (ShapeKind)random.Next(1, 7),
            (Treatment)random.Next(1, 7), random.Next(0, 1000), birth, life);
}

// One period is the unit square. Render complete translated copies, including
// the four corners; the bounded shape size means adjacent tiles suffice.
internal sealed class SourceRenderer : IDisposable
{
    internal const int TileSize = 768;
    private readonly SKBitmap tile = new(TileSize, TileSize, SKColorType.Rgba8888, SKAlphaType.Premul);
    private readonly SKCanvas canvas;
    private readonly Dictionary<ShapeKind, SKPath> paths = new();
    private readonly SKPaint paint = new() { IsAntialias = true, StrokeJoin = SKStrokeJoin.Round, StrokeCap = SKStrokeCap.Round };
    private bool disposed;
    internal SKBitmap Tile => tile;

    internal SourceRenderer()
    {
        canvas = new(tile);
        // Original normalized SVG path definitions. Each is realized once.
        paths[ShapeKind.Petals] = SKPath.ParseSvgPathData("M0 -1 C.34 -.98 .24 -.43 .2 -.34 C.58 -.7 1 -.49 .9 -.14 C.83 .12 .46 .13 .3 .22 C.64 .42 .6 .91 .26 .95 C-.03 .98 -.12 .54 -.19 .3 C-.38 .72 -.94 .64 -.96 .26 C-.95 -.04 -.5 -.12 -.31 -.19 C-.7 -.4 -.6 -.91 -.3 -.92 C-.14 -.94 -.09 -.62 0 -1 Z");
        paths[ShapeKind.Stars] = SKPath.ParseSvgPathData("M0 -1 L.18 -.29 .87 -.5 .35 .06 .87 .5 .17 .35 0 1 -.17 .35 -.87 .5 -.35 .06 -.87 -.5 -.18 -.29 Z");
        paths[ShapeKind.Polygons] = SKPath.ParseSvgPathData("M0 -1 L.866 -.5 .866 .5 0 1 -.866 .5 -.866 -.5 Z");
        paths[ShapeKind.Crescents] = SKPath.ParseSvgPathData("M.65 -.77 A1 1 0 1 0 .65 .77 C-.65 .55 -.65 -.55 .65 -.77 Z");
        paths[ShapeKind.Curves] = SKPath.ParseSvgPathData("M-.95 .23 C-.8 -.65 -.2 -1 .55 -.66 C1 -.45 1 .12 .55 .38 C.24 .55 -.1 .26 .03 -.04 C.18 -.37 .66 -.1 .48 .08 C.29 .22 .19 -.04 .26 -.1 C-.03 .44 .52 .96 -.12 .91 C-.59 .88 -.43 .48 -.95 .23 Z");
        paths[ShapeKind.Rings] = SKPath.ParseSvgPathData("M0 -1 A1 1 0 1 1 0 1 A1 1 0 1 1 0 -1 Z M0 -.56 A.56 .56 0 1 1 0 .56 A.56 .56 0 1 1 0 -.56 Z");
        paths[ShapeKind.Rings].FillType = SKPathFillType.EvenOdd;
    }

    internal void Render(SourceScene scene, StudioSettings settings)
    {
        var palette = Colors(settings.Palette.Value, settings.Custom.Value);
        var pattern = settings.Patterns.Value;
        var shapes = settings.Shapes.Value;
        canvas.Clear(palette[0]);
        canvas.Save();
        canvas.Scale(TileSize, TileSize);
        // Tiny repeated points give the quieter negative space its own texture.
        paint.Style = SKPaintStyle.Fill;
        paint.Color = palette[2].WithAlpha(38);
        for (int y = 0; y < 24; y++)
            for (int x = 0; x < 24; x++)
                canvas.DrawCircle((x + .5f) / 24, (y + .5f) / 24, .0013f, paint);
        foreach (var shape in scene.Shapes)
        {
            float opacity = shape.Opacity(scene.Time);
            if (opacity <= 0) continue;
            var path = paths[shapes.Kind == ShapeKind.Mixed ? shape.Kind : shapes.Kind];
            var treatment = pattern.Treatment == Treatment.Mixed ? shape.Treatment : pattern.Treatment;
            float radius = shape.Scale * shapes.Size * .5f;
            SKColor primary = palette[1 + shape.ColorIndex % (palette.Length - 1)];
            SKColor secondary = palette[1 + (shape.ColorIndex + 2) % (palette.Length - 1)];
            foreach (var (x, y) in Copies(shape.X, shape.Y, radius * 1.2f))
            {
                canvas.Save();
                canvas.Translate((float)x, (float)y);
                canvas.RotateDegrees(shape.Angle);
                canvas.Scale(radius, radius);
                DrawShape(path, treatment, primary, secondary, opacity, pattern);
                canvas.Restore();
            }
        }
        canvas.Restore();
        canvas.Flush();
        tile.NotifyPixelsChanged();
    }

    internal static IEnumerable<(double X, double Y)> Copies(double x, double y, double radius)
    {
        for (int iy = -1; iy <= 1; iy++)
        for (int ix = -1; ix <= 1; ix++)
        {
            double a = x + ix, b = y + iy;
            if (a + radius >= 0 && a - radius <= 1 && b + radius >= 0 && b - radius <= 1)
                yield return (a, b);
        }
    }

    private void DrawShape(SKPath path, Treatment treatment, SKColor primary, SKColor secondary,
        float opacity, PatternSettings pattern)
    {
        // Layered translucent interiors plus fine luminous rims; treatments share
        // the same geometry. Stroke dimensions are relative to the shape.
        if (treatment == Treatment.Filled)
        {
            paint.Style = SKPaintStyle.Fill;
            paint.Color = Alpha(primary, opacity, 220);
            canvas.DrawPath(path, paint);
            return;
        }
        if (treatment != Treatment.Outline)
        {
            paint.Style = SKPaintStyle.Fill;
            using var gradient = SKShader.CreateRadialGradient(new(-.21f,-.28f), 1.27f,
                [Alpha(primary, opacity, 215), Alpha(secondary, opacity, 78)], null, SKShaderTileMode.Clamp);
            paint.Color = SKColors.White;
            paint.Shader = gradient;
            canvas.DrawPath(path, paint);
            paint.Shader = null;
        }
        if (treatment == Treatment.LinearStripes || treatment == Treatment.RadialStripes)
        {
            canvas.Save();
            canvas.ClipPath(path, SKClipOperation.Intersect, true);
            paint.Color = Alpha(secondary, opacity, 180);
            paint.Style = SKPaintStyle.Stroke;
            paint.StrokeWidth = Math.Max(pattern.Outline, .075f / MathF.Sqrt(pattern.Density));
            if (treatment == Treatment.LinearStripes)
                for (int i = -pattern.Density; i <= pattern.Density; i++)
                {
                    float p = i * 1.4f / pattern.Density;
                    canvas.DrawLine(p - .6f, -1.2f, p + .6f, 1.2f, paint);
                }
            else
                for (int i = 0; i < pattern.Density * 2; i++)
                {
                    double angle = i * Math.Tau / (pattern.Density * 2);
                    canvas.DrawLine(0, 0, (float)Math.Cos(angle) * 1.4f, (float)Math.Sin(angle) * 1.4f, paint);
                }
            canvas.Restore();
        }
        paint.Style = SKPaintStyle.Stroke;
        paint.StrokeWidth = pattern.Outline * 2.5f;
        paint.Color = Alpha(secondary, opacity, 55);
        canvas.DrawPath(path, paint);
        paint.StrokeWidth = pattern.Outline;
        paint.Color = Alpha(primary, opacity, 240);
        canvas.DrawPath(path, paint);
        if (treatment == Treatment.Contours)
        {
            int count = Math.Min(pattern.Density, 12);
            for (int i = 1; i < count; i++)
            {
                float scale = 1 - i * .82f / count;
                canvas.Save(); canvas.Scale(scale, scale);
                paint.Color = Alpha(i % 2 == 0 ? primary : secondary, opacity, 180);
                canvas.DrawPath(path, paint); canvas.Restore();
            }
        }
    }

    private static SKColor Alpha(SKColor c, float opacity, int alpha) =>
        c.WithAlpha((byte)Math.Clamp(MathF.Round(alpha * opacity * c.Alpha / 255f), 0, 255));

    internal static SKColor[] Colors(Palette palette, rgba_f custom)
    {
        static SKColor[] Parse(params string[] values) => values.Select(SKColor.Parse).ToArray();
        return palette switch
        {
            Palette.Ember => Parse("#1A0B19","#FFCC73","#FF694A","#E62465","#F7A842","#A12555","#FFE9B4"),
            Palette.Botanical => Parse("#071F20","#C1F2A1","#279A88","#D6AB65","#5478B4","#84C7AB","#EA7694"),
            Palette.Moonlight => Parse("#0A102C","#D6E7F6","#798AD8","#A5C9E4","#5578B1","#B6A1DE","#7AC5C9"),
            Palette.Custom => [new(12,15,28), NewLib_Crystal.ColorParameterEditor.DisplayColor(custom),
                NewLib_Crystal.ColorParameterEditor.DisplayColor(new(custom.g,custom.b,custom.r,custom.a)),
                NewLib_Crystal.ColorParameterEditor.DisplayColor(new(custom.b,custom.r,custom.g,custom.a)), new(235,229,205)],
            _ => Parse("#0B102A","#46E1D0","#AD7EFA","#F5B85C","#EE669D","#4B8CDE","#9DE9B9")
        };
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        foreach (var p in paths.Values) p.Dispose();
        paint.Dispose(); canvas.Dispose(); tile.Dispose();
    }
}
