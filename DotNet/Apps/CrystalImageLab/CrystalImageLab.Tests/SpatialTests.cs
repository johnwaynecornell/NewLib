using Lightning;
using NewLib;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class SpatialTests
{
    private static FEisel Source() => new(new rgba_f[,]
    {
        { new(0, -2, 4, 1), new(10, -2, 4, 1), new(20, -2, 4, 1) },
        { new(30, -2, 4, 1), new(40, -2, 4, 1), new(50, -2, 4, 1) }
    });

    [Theory]
    [InlineData(SpatialBoundary.Wrap, 20, 0, 10)]
    [InlineData(SpatialBoundary.Clamp, 0, 20, 0)]
    [InlineData(SpatialBoundary.Mirror, 10, 10, 5)]
    [InlineData(SpatialBoundary.Transparent, 0, 0, 0)]
    public void BoundaryPoliciesAtNegativeAndPositiveEdges(SpatialBoundary boundary, float left, float right, float fractional)
    {
        var source = Source();
        Assert.Equal(left, SpatialSampling.Sample(source, -1, 0, boundary, SpatialInterpolation.Nearest).r);
        Assert.Equal(right, SpatialSampling.Sample(source, 3, 0, boundary, SpatialInterpolation.Nearest).r);
        Assert.Equal(fractional, SpatialSampling.Sample(source, -.5, 0, boundary).r);
        Assert.Equal(10, SpatialSampling.Sample(source, .5, 0, boundary, SpatialInterpolation.Nearest).r);
        Assert.Equal(0, SpatialSampling.Sample(source, -.5, 0, boundary, SpatialInterpolation.Nearest).r);
    }

    [Fact]
    public void BilinearWrapInterpolatesBothSeamsAndUsesNegativeFloor()
    {
        var source = Source();
        Assert.Equal(new rgba_f(25, -2, 4, 1), SpatialSampling.Sample(source, 2.5, 1.5));
        Assert.Equal(new rgba_f(25, -2, 4, 1), SpatialSampling.Sample(source, -.5, -.5));
        Assert.Equal(new rgba_f(20, -2, 4, 1), SpatialSampling.Sample(source, .5, .5));
        Assert.Equal(SpatialSampling.Sample(source, 2.5, 1.5), SpatialSampling.Sample(source, 302.5, -198.5));
        // Mirror has no duplicated endpoint: ...2 1 0 1 2 1 0...
        Assert.Equal(source.m[0, 0], SpatialSampling.Sample(source, 4, 0, SpatialBoundary.Mirror));
        Assert.Equal(source.m[1, 2], SpatialSampling.Sample(source, 2, -1, SpatialBoundary.Mirror));
    }

    [Theory]
    [InlineData(SpatialBoundary.Wrap)]
    [InlineData(SpatialBoundary.Clamp)]
    [InlineData(SpatialBoundary.Mirror)]
    public void SingletonAndHugeFiniteCoordinates(SpatialBoundary boundary)
    {
        var source = new FEisel(new rgba_f[,] { { new(3, -2, .75f, .25f) } });
        Assert.Equal(source.m[0, 0], SpatialSampling.Sample(source, -.75, 9.5, boundary));
        Assert.Equal(source.m[0, 0], SpatialSampling.Sample(source, double.MaxValue, -double.MaxValue, boundary));
        var line = new FEisel(new rgba_f[,] { { new(1, 0, 0, 1), new(3, 0, 0, 1) } });
        Assert.Equal(2, SpatialSampling.Sample(line, .5, -88, boundary).r);
    }

    [Fact]
    public void AlphaWeightedBilinearHasNoTransparentBlackFringeAndNoClamp()
    {
        var source = new FEisel(new rgba_f[,] { { new(2, -3, .5f, .5f), new(4, 5, 6, 1) } });
        Assert.Equal(new rgba_f(2, -3, .5f, .25f), SpatialSampling.Sample(source, -.5, 0, SpatialBoundary.Transparent));
        Assert.Equal(default(rgba_f), SpatialSampling.Sample(source, -1, 0, SpatialBoundary.Transparent));
        var blended = SpatialSampling.Sample(source, .5, 0);
        Assert.Equal(.75f, blended.a);
        Assert.InRange(Math.Abs(10f / 3 - blended.r), 0, .00001f);
        Assert.InRange(Math.Abs(7f / 3 - blended.g), 0, .00001f);
        source.m[0, 1] = new(10, 20, 30, 0);
        Assert.Equal(new rgba_f(2, -3, .5f, .25f), SpatialSampling.Sample(source, .5, 0));
        Assert.Equal(source.m[0, 1], SpatialSampling.Sample(source, 1, 0));
        source.m[0, 0] = new(2, -3, .5f, 0);
        Assert.Equal(new rgba_f(6, 8.5f, 15.25f, 0), SpatialSampling.Sample(source, .5, 0));
        source.m[0, 0] = new(2, -3, .5f, -1);
        source.m[0, 1] = new(10, 20, 30, 1);
        Assert.Equal(new rgba_f(6, 8.5f, 15.25f, 0), SpatialSampling.Sample(source, .5, 0));
    }

    [Fact]
    public void RejectsInvalidCoordinatesPoliciesAndAliasing()
    {
        var source = Source();
        Assert.Throws<ArgumentOutOfRangeException>(() => SpatialSampling.Sample(source, double.NaN, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => SpatialSampling.Sample(source, 0, double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => SpatialSampling.Sample(source, 0, 0, (SpatialBoundary)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => SpatialSampling.Sample(source, 0, 0, interpolation: (SpatialInterpolation)99));
        Assert.Throws<ArgumentException>(() => SpatialSampling.Sample(new FEisel(0, 1), 0, 0));
        Assert.Throws<ArgumentException>(() => SpatialTransform.Apply(source, new FEisel(source.m), (x, y) => (x, y)));
        var target = new FEisel(1, 2);
        SpatialTransform.Apply(source, target, (x, y) => (2, y));
        Assert.Equal(source.m[0, 2], target.m[0, 0]);
        Assert.Equal(source.m[1, 2], target.m[1, 0]);
        Assert.Throws<ArgumentOutOfRangeException>(() => SpatialTransform.Apply(source, (_, _) => (double.NaN, 0)));
    }

    [Fact]
    public void CrossWaveUsesOriginalCoordinatesAndPhaseInTurns()
    {
        var wave = new CrossWave(.25, -.5, 1, 1, 0, .25);
        var (u, v) = wave.MapNormalized(0, .25);
        Assert.Equal(.25, u, 12);
        Assert.Equal(-.25, v, 12); // v uses original u=0, not displaced u=.25
        var phase = new CrossWave(.25, 0, 2, 1, .25, 0);
        Assert.Equal(.25, phase.MapNormalized(0, 0).U, 12);
        Assert.Equal(-.25, phase.MapNormalized(0, 1).U, 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => new CrossWave(periodX: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CrossWave(periodY: double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CrossWave(amplitudeX: double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CrossWave(phaseY: double.NaN));
    }

    [Theory]
    [InlineData(SpatialBoundary.Wrap)]
    [InlineData(SpatialBoundary.Clamp)]
    [InlineData(SpatialBoundary.Mirror)]
    [InlineData(SpatialBoundary.Transparent)]
    public void CrossWaveIdentityIsExactAndIndependent(SpatialBoundary boundary)
    {
        var source = Source();
        source.m[0, 0] = new(1.234567f, -3, 7, 0);
        source.m[1, 2] = new(-1, 100, .5f, -.5f);
        var before = source.m.Cast<rgba_f>().ToArray();
        foreach (var mode in Enum.GetValues<SpatialInterpolation>())
        {
            var result = new CrossWave(0, 0).Apply(source, boundary, mode);
            Assert.Equal(source.Width, result.Width);
            Assert.Equal(source.Height, result.Height);
            Assert.NotSame(source.m, result.m);
            Assert.Equal(before, result.m.Cast<rgba_f>());
        }
        Assert.Equal(before, source.m.Cast<rgba_f>());
    }

    [Fact]
    public void CrossWavePixelCentersAndParallelFailureRecovery()
    {
        var source = Source();
        // Row zero has v=.25, row one v=.75: horizontal offsets +1 and -1.
        var wave = new CrossWave(1.0 / 3, 0);
        var serial = wave.Apply(source, interpolation: SpatialInterpolation.Nearest);
        Assert.Equal(new float[] { 10, 20, 0, 50, 30, 40 }, serial.m.Cast<rgba_f>().Select(p => p.r));
        var blend = new CrossWave(-.13, .21, .7, 1.2, .2, -.15);
        var expected = blend.Apply(source, SpatialBoundary.Mirror);
        var previous = _Threading.Batch.batch;
        var batch = new _Threading.Batch(3);
        try
        {
            _Threading.Batch.batch = batch;
            Assert.Equal(expected.m.Cast<rgba_f>(), blend.Apply(source, SpatialBoundary.Mirror).m.Cast<rgba_f>());
            Assert.Throws<InvalidOperationException>(() => SpatialTransform.Apply(source, (x, y) => throw new InvalidOperationException("mapping")));
            Assert.Equal(serial.m.Cast<rgba_f>(), wave.Apply(source, interpolation: SpatialInterpolation.Nearest).m.Cast<rgba_f>());
        }
        finally
        {
            _Threading.Batch.batch = previous;
            batch.Exit();
            batch.Complete?.Dispose();
            batch.Initiate.Dispose();
        }
    }
}
