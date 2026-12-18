using CrystalImageLab.Operations;
using Lightning;
using NewLib;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class ProcessingTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void WorkerRejectsDuplicateAndRecoversAfterFailure(int workers)
    {
        using var worker = new ProcessingWorker(workers);
        using var started = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var source = new ImageDocument(new FEisel(3, 2), "test.png");
        var request = new ProcessingRequest(source, "fail", new("Failure", image =>
        {
            started.Set();
            release.Wait(TimeSpan.FromSeconds(5));
            throw new InvalidOperationException("expected");
        }));
        Assert.True(worker.TrySubmit(request));
        try
        {
            Assert.True(started.Wait(TimeSpan.FromSeconds(5)));
            Assert.False(worker.TrySubmit(request));
        }
        finally { release.Set(); }
        ProcessingCompletion? completion = null;
        Assert.True(SpinWait.SpinUntil(() => worker.TryTake(out completion), TimeSpan.FromSeconds(5)));
        Assert.Same(request, completion!.Request);
        Assert.IsType<InvalidOperationException>(completion.Error);
        Assert.Null(completion.Image);
        Assert.True(worker.TrySubmit(new(source, "invert", new("Invert", image =>
        {
            Assert.Equal(workers > 1 ? workers : 0, _Threading.Batch.batch?.Cores ?? 0);
            return new InvertOperation().Capture().Apply(image);
        }))));
        Assert.True(SpinWait.SpinUntil(() => worker.TryTake(out completion), TimeSpan.FromSeconds(5)));
        Assert.Null(completion!.Error);
        Assert.NotSame(source.Image.m, completion.Image!.m);
        Assert.False(worker.IsBusy);
    }
}
