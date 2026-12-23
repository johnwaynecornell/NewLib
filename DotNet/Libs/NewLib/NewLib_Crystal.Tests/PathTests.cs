using CrystalSkia.net;
using Lightning;
using NewLib;
using NewLib_Skia;
using PathArtSpecimen;
using SkiaSharp;
using Xunit;

namespace NewLib_Crystal.Tests;

public class PathTests
{
    [Fact]
    public void ContoursAndClosureSurviveSourceDisposal()
    {
        PathAdapter adapter;
        using (var shape = new SKPath())
        {
            shape.MoveTo(-3, -2);
            shape.LineTo(5, -2);
            shape.LineTo(5, 4);
            shape.Close();
            shape.MoveTo(100, 100);
            shape.LineTo(103, 100);
            adapter = SkiaPathAdapter.Convert(shape);
            shape.Reset();
        }
        Assert.Equal(4, adapter.pathIndex);
        Assert.Equal(-3, adapter.path[2].B.x);
        Assert.Equal(-2, adapter.path[2].B.y);
        Assert.Equal(100, adapter.path[3].A.x);
        Assert.Equal(103, adapter.path[3].B.x);
        adapter.BoundingBox(out var low, out var high);
        Assert.Equal(-3, low.x);
        Assert.Equal(103, high.x);
        Assert.Equal(100, high.y);
    }

    [Fact]
    public void EmptyAndDegeneratePathsHaveNoEdges()
    {
        using var path = new SKPath();
        path.MoveTo(2, 3);
        path.LineTo(2, 3);
        path.QuadTo(2, 3, 2, 3);
        path.Close();
        var adapter = SkiaPathAdapter.Convert(path);
        Assert.Equal(0, adapter.pathIndex);
        Assert.Equal(-1, adapter.Nearest(new Pnt2D_d(0, 0)).i);
        Assert.True(double.IsPositiveInfinity(adapter.Nearest(new Pnt2D_d(0, 0)).mv));
        Assert.Throws<ArgumentOutOfRangeException>(() => SkiaPathAdapter.Convert(path, 6));
    }

    [Fact]
    public void QuadraticAndCubicRetainControlPoints()
    {
        using var path = new SKPath();
        path.MoveTo(-2, 3);
        path.QuadTo(11, -7, 20, 15);
        path.CubicTo(23, 25, 31, -8, 40, 5);
        var a = SkiaPathAdapter.Convert(path);
        Assert.Equal(7, a.pathIndex);
        Assert.Equal(11, a.path[1].A.x);
        Assert.Equal(-7, a.path[1].A.y);
        Assert.Equal(31, a.path[5].A.x);
        Assert.Equal(-8, a.path[5].A.y);
        Assert.Equal(40, a.path[6].A.x);
        Assert.True(a.containsCurve);
        Assert.Throws<InvalidOperationException>(() => a.Nearest(new Pnt2D_d(0, 0)));
        Assert.Throws<InvalidOperationException>(() => a.Compute(3, 3));
    }

    [Fact]
    public void ExpandedStateTracksGeometryAndQueriesExplainRecovery()
    {
        var path = new PathAdapter();
        Assert.True(path.IsExpanded);
        path.Line(new Pnt2D_d(0, 0), new Pnt2D_d(1, 2));
        path.Circle(new Pnt2D_d(3, 4), 2, false);
        Assert.True(path.IsExpanded);
        Assert.Same(path, path.Expand(1));
        path.Bezier(new[] { new Pnt2D_d(0, 0), new Pnt2D_d(4, 5), new Pnt2D_d(0, 1) });
        Assert.False(path.IsExpanded);
        var nearestError = Assert.Throws<InvalidOperationException>(() => path.Nearest(new Pnt2D_d(0, 0)));
        var computeError = Assert.Throws<InvalidOperationException>(() => path.Compute(2, 2));
        Assert.Contains("use the returned PathAdapter", nearestError.Message);
        Assert.Equal(nearestError.Message, computeError.Message);

        var expanded = path.Expand(1);
        Assert.NotSame(path, expanded);
        Assert.True(expanded.IsExpanded);
        Assert.False(path.IsExpanded);
        Assert.Equal(2, expanded.Compute(2, 2).GetLength(0));
        path.ClearPath();
        Assert.True(path.IsExpanded);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StrayBezierRecordsCannotBeQueriedAsCircles(bool end)
    {
        var path = new PathAdapter();
        if (end) path.BezierEnd(new Pnt2D_d(1, 2));
        else path.BezierControl(new Pnt2D_d(1, 2));

        Assert.False(path.IsExpanded);
        Assert.Throws<InvalidOperationException>(() => path.Nearest(new Pnt2D_d(0, 0)));
        Assert.Throws<InvalidOperationException>(() => path.Compute(2, 2));
        Assert.Throws<InvalidOperationException>(() => path.Expand(1));
    }

    [Fact]
    public void WeightedConicMatchesNativeCircle()
    {
        using var circle = new SKPath();
        circle.AddCircle(50, 50, 30);
        var a = SkiaPathAdapter.Convert(circle, 4).Expand(.5);
        Assert.False(a.containsCurve);
        for (int i = 0; i < 72; i++)
        {
            double angle = i * Math.Tau / 72;
            var p = new Pnt2D_d(50 + 30 * Math.Cos(angle), 50 + 30 * Math.Sin(angle));
            Assert.InRange(Math.Abs(a.Nearest(p).mv), 0, .06);
        }
        a.OutputBoundingBox(out var low, out var high);
        Assert.InRange(low.x, 19.99, 20.01);
        Assert.InRange(high.y, 79.99, 80.01);
    }

    [Fact]
    public void CoincidentEndpointsDoNotHideCurveExcursion()
    {
        var a = new PathAdapter();
        a.Bezier(new[] { new Pnt2D_d(0, 0), new Pnt2D_d(100, 0), new Pnt2D_d(0, 0) });
        var expanded = a.Expand(1);
        Assert.True(expanded.pathIndex > 50);
        Assert.InRange(Math.Abs(expanded.Nearest(new Pnt2D_d(50, 0)).mv), 0, 1e-9);
        a.ClearPath();
        Assert.False(a.containsCurve);
        Assert.Same(a, a.Expand(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => a.Expand(0));
    }

    [Fact]
    public void ExpansionUsesFinalScaleWithoutInvertingOutputMatrix()
    {
        var a = new PathAdapter { inputMatrix = Mat2D_d.translate(-5, 7) };
        a.Bezier(new[] { new Pnt2D_d(0, 0), new Pnt2D_d(0, 20), new Pnt2D_d(10, 0) });
        int count = a.Expand(1).pathIndex;
        a.outputMatrix = Mat2D_d.scale(-3, 4);
        var expanded = a.Expand(1);
        Assert.True(expanded.pathIndex > count);
        expanded.OutputBoundingBox(out var low, out var high);
        Assert.Equal(-15, low.x, 8);
        Assert.Equal(15, high.x, 8);
        Assert.Equal(28, low.y, 8);
        Assert.Equal(68, high.y, 8);
        a.outputMatrix = Mat2D_d.scale(0, 1);
        Assert.True(a.Expand(1).pathIndex > 1);
        a.outputMatrix = Mat2D_d.rotate_xy(Math.PI / 2);
        a.OutputBoundingBox(out low, out high);
        Assert.Equal(-27, low.x, 8);
        Assert.Equal(5, high.y, 8);
    }

    [Fact]
    public void DirectedEdgeSignIsNotFillClassification()
    {
        var a = new PathAdapter();
        a.Line(new Pnt2D_d(0, 0), new Pnt2D_d(10, 0));
        Assert.Equal(3, a.Nearest(new Pnt2D_d(5, 3)).mv, 9);
        Assert.Equal(-3, a.Nearest(new Pnt2D_d(5, -3)).mv, 9);
        Assert.Equal(5, a.Nearest(new Pnt2D_d(13, 4)).mv, 9);
        a.outputMatrix = Mat2D_d.scale(-1, 1);
        Assert.Equal(-3, a.Nearest(new Pnt2D_d(-5, 3)).mv, 9);

        using var p = new SKPath { FillType = SKPathFillType.EvenOdd };
        p.AddRect(new SKRect(2, 2, 30, 30), SKPathDirection.Clockwise);
        p.AddRect(new SKRect(10, 10, 22, 22), SKPathDirection.Clockwise);
        var field = ArtField.Compute(p, SkiaPathAdapter.Convert(p), 34, 34);
        Assert.True(field.Inside[5, 5]);
        Assert.False(field.Inside[16, 16]);
        p.FillType = SKPathFillType.Winding;
        Assert.True(p.Contains(16, 16));
        Assert.Equal(6, Math.Abs(field.Distances[16, 16].mv), 8);
    }

    [Fact]
    public void ExpandedOutlineAgreesWithNativeFillAwayFromEdge()
    {
        using var original = SKPath.ParseSvgPathData("M 5 20 Q 20 -4 35 20 C 48 45 1 45 5 20 Z");
        var a = SkiaPathAdapter.Convert(original).Expand(.5);
        using var polygon = new SKPath();
        polygon.MoveTo((float)a.path[0].A.x, (float)a.path[0].A.y);
        for (int i = 0; i < a.pathIndex; i++)
            polygon.LineTo((float)a.path[i].B.x, (float)a.path[i].B.y);
        polygon.Close();
        using var bitmap = new SKBitmap(48, 48);
        using var canvas = new SKCanvas(bitmap);
        using var paint = new SKPaint { Color = SKColors.White, IsAntialias = false };
        canvas.Clear(SKColors.Transparent);
        canvas.DrawPath(original, paint);
        for (int y = 0; y < 48; y++)
        for (int x = 0; x < 48; x++)
        {
            var sample = new Pnt2D_d(x + .5, y + .5);
            if (Math.Abs(a.Nearest(sample).mv) > 1)
                Assert.Equal(bitmap.GetPixel(x, y).Alpha > 0, polygon.Contains(x + .5f, y + .5f));
        }
    }

    [Fact]
    public void SerialAndLightningFieldMatch()
    {
        using var path = new SKPath();
        path.AddOval(new SKRect(3, 4, 19, 24));
        var a = SkiaPathAdapter.Convert(path).Expand(1);
        a.Circle(new Pnt2D_d(4, 7), 2, true);
        a.outputMatrix = Mat2D_d.translate(1, 2) * Mat2D_d.rotate_xy(.2);
        var serial = a.Compute(23, 29);
        for (int y = 0; y < 29; y++)
        for (int x = 0; x < 23; x++)
        {
            var direct = a.Nearest(new Pnt2D_d(x, y));
            Assert.Equal(direct, serial[y, x]);
        }
        try
        {
            _Threading.Batch.batch = new _Threading.Batch(2);
            var parallel = a.Compute(23, 29);
            for (int y = 0; y < 29; y++)
            for (int x = 0; x < 23; x++)
            {
                Assert.Equal(serial[y, x], parallel[y, x]);
            }
        }
        finally
        {
            _Threading.Batch.batch?.Exit();
            _Threading.Batch.batch = null;
        }
    }

    [Fact]
    public void PaletteApplicationUsesStraightAlphaAndCanReuseField()
    {
        using var path = new SKPath();
        path.AddRect(new SKRect(3, 3, 12, 12));
        var field = ArtField.Compute(path, SkiaPathAdapter.Convert(path), 20, 18);
        var image = new FEisel(20, 18);
        var palette = new Palette();
        palette.Add(-1, new rgba_d(2, -.5, .5, .5));
        palette.Add(0, new rgba_d(2, -.5, .5, .5));
        palette.Add(1, new rgba_d(2, -.5, .5, 0));
        field.Paint(image, palette, 3);
        Assert.Equal(2f, image.m[7, 7].r);
        Assert.Equal(-.5f, image.m[7, 7].g);
        Assert.Equal(.5f, image.m[7, 7].a);
        Assert.Equal(0f, image.m[0, 0].a);
        field.Paint(image, palette, 3);
        Assert.Equal(.75f, image.m[7, 7].a);
        Assert.Equal(2f, image.m[7, 7].r);
    }

    [Fact]
    public void ReversedAndOverlappingContoursKeepDirectionAndFillDistinct()
    {
        using var clockwise = new SKPath();
        using var counter = new SKPath();
        clockwise.AddRect(new SKRect(2, 2, 18, 18), SKPathDirection.Clockwise);
        counter.AddRect(new SKRect(2, 2, 18, 18), SKPathDirection.CounterClockwise);
        var p = new Pnt2D_d(10, 4);
        var a = SkiaPathAdapter.Convert(clockwise);
        var b = SkiaPathAdapter.Convert(counter);
        Assert.Equal(a.Nearest(p).mv, -b.Nearest(p).mv, 8);
        Assert.True(clockwise.Contains(10, 4));
        Assert.True(counter.Contains(10, 4));
        clockwise.AddRect(new SKRect(8, 8, 25, 25));
        clockwise.FillType = SKPathFillType.EvenOdd;
        Assert.False(clockwise.Contains(12, 12));
        clockwise.FillType = SKPathFillType.Winding;
        Assert.True(clockwise.Contains(12, 12));
    }

    [Fact]
    public void PngExportQuantizesOnlyExportAndRefusesOverwrite()
    {
        var image = new FEisel(3, 2);
        image.m[1, 2] = new rgba_f(2, -.5f, .5f, .5f);
        string file = Path.Combine(Path.GetTempPath(), $"path-art-{Guid.NewGuid():N}.png");
        try
        {
            ArtField.SavePng(image, file);
            using var decoded = SKBitmap.Decode(file);
            Assert.Equal(3, decoded.Width);
            Assert.Equal(2, decoded.Height);
            var p = decoded.GetPixel(2, 1);
            Assert.Equal(255, p.Red);
            Assert.Equal(0, p.Green);
            Assert.InRange((int)p.Blue, 126, 129);
            Assert.Equal(128, p.Alpha);
            Assert.Equal(2f, image.m[1, 2].r);
            Assert.Throws<IOException>(() => ArtField.SavePng(image, file));
        }
        finally { File.Delete(file); }
    }

    [Theory]
    [InlineData("A")]
    [InlineData("O")]
    [InlineData("B")]
    [InlineData("g")]
    [InlineData("Q")]
    public void RendererGlyphOutlines(string glyph)
    {
        var renderer = new AnsiSkiaRenderer { FontFamily = "DejaVu Sans" };
        var face = renderer.TypefaceForGlyph(glyph);
        var font = renderer.GetFont(face, 60, false, false);
        Assert.True(font.ContainsGlyphs(glyph));
        Assert.True(font.MeasureText(glyph) > 0);
        using var path = font.GetTextPath(glyph, SKPoint.Empty);
        Assert.NotNull(path);
        Assert.False(path.IsEmpty);
        Assert.True(SkiaPathAdapter.Convert(path).Expand(1).pathIndex > 0);
        using var single = font.GetGlyphPath(font.GetGlyphs(glyph)[0]);
        Assert.NotNull(single);
        Assert.False(single.IsEmpty);
        Assert.Same(font, renderer.GetFont(face, 60, false, false));
        using var space = font.GetTextPath(" ", SKPoint.Empty);
        Assert.True(space == null || space.IsEmpty);
        Assert.True(font.MeasureText(" ") > 0);
    }
}
