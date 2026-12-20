using Lightning;
using NewLib;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class ResizeTests
{
    private static FEisel Line() => new(new rgba_f[,] { { new(0, -2, 4, 1), new(10, -2, 4, 1), new(20, -2, 4, 1) } });

    [Theory]
    [InlineData(ResizeResampling.DdaNearest, 0, 10)]
    [InlineData(ResizeResampling.Nearest, 0, 20)]
    [InlineData(ResizeResampling.Bilinear, 2.5f, 17.5f)]
    [InlineData(ResizeResampling.Area, 10f / 3, 50f / 3)]
    public void FractionalReductionConventions(ResizeResampling method, float a, float b)
    {
        var source = Line();
        var result = ImageResize.Apply(source, 2, 1, method: method);
        Assert.Equal(a, result.m[0, 0].r, .00001f);
        Assert.Equal(b, result.m[0, 1].r, .00001f);
        Assert.Equal(-2, result.m[0, 0].g);
        Assert.Equal(4, result.m[0, 0].b);
        Assert.Equal(1, result.m[0, 0].a);
        Assert.Equal(20, source.m[0, 2].r);
    }

    [Fact]
    public void EnlargementDistinguishesEdgeAndCenterNearest()
    {
        var source = new FEisel(new rgba_f[,] { { new(0, 0, 0, 1), new(10, 0, 0, 1) } });
        Assert.Equal(new[] { 0f, 0f, 10f }, ImageResize.Apply(source, 3, 1, method: ResizeResampling.DdaNearest).m.Cast<rgba_f>().Select(c => c.r));
        Assert.Equal(new[] { 0f, 10f, 10f }, ImageResize.Apply(source, 3, 1, method: ResizeResampling.Nearest).m.Cast<rgba_f>().Select(c => c.r));
        Assert.Equal(new[] { 0f, 5f, 10f }, ImageResize.Apply(source, 3, 1, method: ResizeResampling.Bilinear).m.Cast<rgba_f>().Select(c => c.r));
        Assert.Equal(new[] { 0f, 5f, 10f }, ImageResize.Apply(source, 3, 1, method: ResizeResampling.Area).m.Cast<rgba_f>().Select(c => c.r));
    }

    [Theory]
    [InlineData(ResizeResampling.DdaNearest)]
    [InlineData(ResizeResampling.Nearest)]
    [InlineData(ResizeResampling.Bilinear)]
    [InlineData(ResizeResampling.Area)]
    public void IdentityPreservesAllFourChannelsAndOwnership(ResizeResampling method)
    {
        var source = Line();
        source.m[0, 0] = new(-3, 12, .12345678f, 0);
        source.m[0, 1] = new(1, 2, 3, -1);
        foreach (var mode in Enum.GetValues<ResizePlacement>())
        {
            var result = ImageResize.Apply(source, 3, 1, mode, method, new(1, 1, 1, 1));
            Assert.Equal(source.m.Cast<rgba_f>(), result.m.Cast<rgba_f>());
            Assert.NotSame(source.m, result.m);
        }
    }

    [Fact]
    public void EnlargementAndMixedAxisBoxCoverage()
    {
        var source = new FEisel(new rgba_f[,] { { new(0, 0, 0, 1), new(8, 0, 0, 1) },
                                                { new(4, 0, 0, 1), new(12, 0, 0, 1) } });
        // Horizontal enlargement 2→3, vertical reduction 2→1.
        var result = ImageResize.Apply(source, 3, 1, method: ResizeResampling.Area);
        Assert.Equal(new[] { 2f, 6f, 10f }, result.m.Cast<rgba_f>().Select(c => c.r));
        var singleton = new FEisel(new rgba_f[,] { { new(-2, 3, 4, 0) } });
        foreach (var mode in Enum.GetValues<ResizeResampling>())
            Assert.All(ImageResize.Apply(singleton, 7, 3, method: mode).m.Cast<rgba_f>(), c => Assert.Equal(singleton.m[0, 0], c));
    }

    [Fact]
    public void AreaAlphaUsesCoverageAndPreservesHiddenColorOnZero()
    {
        var source = new FEisel(new rgba_f[,] { { new(8, -2, 4, .5f), new(0, 9, 2, 0) } });
        Assert.Equal(new rgba_f(8, -2, 4, .25f), ImageResize.Apply(source, 1, 1, method: ResizeResampling.Area).m[0, 0]);
        source.m[0, 0].a = 0;
        Assert.Equal(new rgba_f(4, 3.5f, 3, 0), ImageResize.Apply(source, 1, 1, method: ResizeResampling.Area).m[0, 0]);
        source.m[0, 0].a = -1; source.m[0, 1].a = 1;
        Assert.Equal(new rgba_f(4, 3.5f, 3, 0), ImageResize.Apply(source, 1, 1, method: ResizeResampling.Area).m[0, 0]);
    }

    [Fact]
    public void FitCentersOddPaddingAndNeverComposites()
    {
        var source = Line(); source.m[0, 0] = new(3, -2, 4, .25f);
        var geometry = new ResizeGeometry(3, 1, 4, 4, ResizePlacement.Fit);
        Assert.Equal((0, 1, 4, 1), (geometry.Left, geometry.Top, geometry.ContentWidth, geometry.ContentHeight));
        var border = new rgba_f(2, 3, -1, .4f);
        foreach (var mode in Enum.GetValues<ResizeResampling>())
        {
            var result = ImageResize.Apply(source, 4, 4, ResizePlacement.Fit, mode, border);
            Assert.Equal(border, result.m[0, 0]);
            Assert.Equal(border, result.m[2, 0]);
            Assert.Equal(border, result.m[3, 3]);
            Assert.Equal(source.m[0, 0], result.m[1, 0]);
        }
        var transparent = ImageResize.Apply(source, 3, 3, ResizePlacement.Fit);
        Assert.Equal(default(rgba_f), transparent.m[0, 0]);
    }

    [Fact]
    public void FillUsesCenteredContinuousCrop()
    {
        var source = Line();
        var g = new ResizeGeometry(3, 1, 2, 1, ResizePlacement.Fill);
        Assert.Equal(.5, g.SourceLeft);
        Assert.Equal(2, g.CropWidth);
        Assert.Equal((.5, 0d), g.SourceCenter(0, 0));
        Assert.Equal(new[] { 5f, 15f }, ImageResize.Apply(source, 2, 1, ResizePlacement.Fill, ResizeResampling.Area).m.Cast<rgba_f>().Select(c => c.r));
        Assert.Equal(new[] { 10f, 20f }, ImageResize.Apply(source, 2, 1, ResizePlacement.Fill, ResizeResampling.Nearest).m.Cast<rgba_f>().Select(c => c.r));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    [InlineData(int.MaxValue, int.MaxValue)]
    [InlineData(32768, 32768)]
    public void RejectsDimensionsBeforeAllocating(int w, int h) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ImageResize.Apply(Line(), w, h));

    [Fact]
    public void AllMethodsAndPlacementsAgreeWithBatch()
    {
        var source = new FEisel(13, 7);
        source.Fill((x, y) => new rgba_f(x - 7, y * .4f, 2, (x + y) / 20f));
        var cases = (from mode in Enum.GetValues<ResizePlacement>()
                     from method in Enum.GetValues<ResizeResampling>()
                     select (mode, method)).ToArray();
        var expected = cases.Select(c => ImageResize.Apply(source, 9, 11, c.mode, c.method).m.Cast<rgba_f>().ToArray()).ToArray();
        var previous = _Threading.Batch.batch;
        var batch = new _Threading.Batch(3);
        try
        {
            _Threading.Batch.batch = batch;
            for (int i = 0; i < cases.Length; i++)
                Assert.Equal(expected[i], ImageResize.Apply(source, 9, 11, cases[i].mode, cases[i].method).m.Cast<rgba_f>());
        }
        finally { _Threading.Batch.batch = previous; batch.Exit(); batch.Complete?.Dispose(); batch.Initiate.Dispose(); }
    }
}
