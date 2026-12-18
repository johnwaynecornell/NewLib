using CrystalImageLab.Operations;
using Lightning;
using NewLib;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class OperationTests
{
    private static FEisel Source()
    {
        var source = new FEisel(3, 2);
        source.Fill((x, y) => new rgba_f(2 + x + y, -.5f, .25f, .25f));
        return source;
    }

    [Fact]
    public void InvertGrayscaleAndSmoothingPreserveWorkingSemantics()
    {
        var source = Source();
        var before = (rgba_f[,])source.m.Clone();
        var invert = new InvertOperation().Capture().Apply(source);
        Assert.Equal(new rgba_f(-1, 1.5f, .75f, .25f), invert.m[0, 0]);
        var gray = new GrayscaleOperation().Capture().Apply(source);
        Assert.Equal(source.m[0, 0].Greyscale, gray.m[0, 0]);
        var smooth = new SmoothOperation();
        smooth.Radius.Value = 0;
        var identity = smooth.Capture().Apply(source);
        Assert.NotSame(source.m, identity.m);
        Assert.Equal(before.Cast<rgba_f>(), identity.m.Cast<rgba_f>());
        smooth.Radius.Value = 1;
        var blurred = smooth.Capture().Apply(source);
        Assert.Equal(new rgba_f(3, -.5f, .25f, .25f), blurred.m[0, 0]);
        Assert.Throws<ArgumentException>(() => smooth.Radius.Value = -1);
        Assert.Equal(before.Cast<rgba_f>(), source.m.Cast<rgba_f>());
        Assert.Equal(0, source.LockCount);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(0)]
    public void SobelIsOpaqueAndUnclamped(int mode)
    {
        var direction = (SobelDirection)mode;
        var source = Source();
        var op = new SobelOperation(); op.Direction.Value = direction;
        var output = op.Capture().Apply(source);
        var expected = direction switch
        {
            SobelDirection.Horizontal => source.SobelHorz(),
            SobelDirection.Vertical => source.SobelVert(),
            _ => FEisel.SobelCombine(source.SobelHorz(), source.SobelVert())
        };
        for (int y = 0; y < output.Height; y++)
        for (int x = 0; x < output.Width; x++)
        {
            var p = expected.m[y, x]; p.a = 1;
            Assert.Equal(p, output.m[y, x]);
        }
        Assert.Contains(output.m.Cast<rgba_f>(), p => Math.Abs(p.r) > 1);
        Assert.All(source.m.Cast<rgba_f>(), p => Assert.Equal(.25f, p.a));
    }

    [Fact]
    public void WeightedKernelAndExecutionSnapshot()
    {
        var source = new FEisel(3, 3);
        source.Fill(new rgba_f(0, 0, 0, .25f)); source.m[1, 1] = new(6, -3, 0, .25f);
        var weighted = new WeightedOperation();
        weighted.Center.Value = 4;
        var capture = weighted.Capture();
        weighted.Center.Value = 1;
        var output = capture.Apply(source);
        Assert.Equal("Weighted(4)", capture.Title);
        Assert.Equal(new rgba_f(2, -1, 0, .25f), output.m[1, 1]);
        Assert.Throws<ArgumentException>(() => weighted.Center.Value = float.NaN);
        Assert.Equal(6f, source.m[1, 1].r);
    }

    [Fact]
    public void BatchSlicingMatchesSerialOnNonSquareImages()
    {
        var source = Source();
        var operations = ImageOperations.Create();
        var second = new ImageDocument(Source(), Path.Combine(Path.GetTempPath(), "second.png"));
        operations.OfType<InterpolateOperation>().Single().Secondary.Value = second;
        var executions = operations.Select(op => op.Capture()).ToArray();
        var expected = executions.Select(op => op.Apply(source)).ToArray();
        var previous = _Threading.Batch.batch;
        var batch = new _Threading.Batch(3);
        try
        {
            _Threading.Batch.batch = batch;
            for (int i = 0; i < executions.Length; i++)
                Assert.Equal(expected[i].m.Cast<rgba_f>(), executions[i].Apply(source).m.Cast<rgba_f>());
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
