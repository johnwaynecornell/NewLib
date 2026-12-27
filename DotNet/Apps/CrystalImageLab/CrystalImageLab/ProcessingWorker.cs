using System.Collections.Concurrent;
using CrystalImageLab.Operations;
using Lightning;
using NewLib;

namespace CrystalImageLab;

internal sealed record ProcessingRequest(ImageDocument Source, string OperationId, OperationExecution Execution, TypesetSettings? Preview = null);
internal sealed record ProcessingCompletion(ProcessingRequest Request, FEisel? Image, Exception? Error, TypographyDiagnostics? Diagnostics = null);

/// <summary>One outstanding job (including unconsumed completion). No UI objects or callbacks cross this boundary.</summary>
internal sealed class ProcessingWorker : IDisposable
{
    private readonly BlockingCollection<ProcessingRequest> requests = new(1);
    private readonly ConcurrentQueue<ProcessingCompletion> completions = new();
    private readonly Thread thread;
    private readonly object gate = new();
    private bool outstanding, disposed;

    internal ProcessingWorker(int workers = 0)
    {
        if (workers is < 0 or > 64) throw new ArgumentOutOfRangeException(nameof(workers));
        thread = new Thread(() => Run(workers)) { Name = "ImageLab processing" };
        thread.Start();
    }

    internal bool IsBusy { get { lock (gate) return outstanding; } }
    internal bool TrySubmit(ProcessingRequest request)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (outstanding) return false;
            outstanding = true;
            requests.Add(request);
            return true;
        }
    }

    internal bool TryTake(out ProcessingCompletion? completion)
    {
        lock (gate)
        {
            if (disposed || !completions.TryDequeue(out completion))
            {
                completion = null;
                return false;
            }
            outstanding = false;
            return true;
        }
    }

    private void Run(int workers)
    {
        _Threading.Batch? batch = null;
        Exception? initializationError = null;
        try
        {
            try
            {
                if (workers > 1) _Threading.Batch.batch = batch = new _Threading.Batch(workers);
            }
            catch (Exception error) { initializationError = error; }

            foreach (var request in requests.GetConsumingEnumerable())
            {
                try
                {
                    if (initializationError is not null) throw new InvalidOperationException("Worker initialization failed.", initializationError);
                    var result = request.Execution.Apply(request.Source.Image);
                    completions.Enqueue(new(request, result, null, request.Execution.Diagnostics));
                }
                catch (Exception error) { completions.Enqueue(new(request, null, error)); }
            }
        }
        finally
        {
            _Threading.Batch.batch = null;
            if (batch is not null)
            {
                batch.Exit();
                batch.Complete?.Dispose();
                batch.Initiate.Dispose();
            }
        }
    }

    // Normal window close waits responsively in the panel. Forced disposal joins synchronously.
    public void Dispose()
    {
        lock (gate)
        {
            if (disposed) return;
            disposed = true;
            requests.CompleteAdding();
        }
        thread.Join();
        requests.Dispose();
        while (completions.TryDequeue(out _)) { }
        lock (gate) outstanding = false;
    }
}
