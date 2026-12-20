using Lightning;
using Xunit;

public class BatchNullableTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NullPayloadAndNullSliceResultsAreSupported(bool parallel)
    {
        var previous = _Threading.Batch.batch;
        var batch = parallel ? new _Threading.Batch(2) : null;
        _Threading.Batch.batch = batch;
        try
        {
            var visited = new bool[8];
            object?[] results = _Threading.Batch.Distribute((start, end, _, payload) =>
            {
                for (long i = start; i < end; i++)
                    visited[i] = payload == null;
                return null;
            }, 0, visited.Length, null);
            Assert.All(visited, value => Assert.True(value));
            Assert.Equal(parallel ? 2 : 1, results.Length);
            Assert.All(results, value => Assert.Null(value));
        }
        finally
        {
            batch?.Exit();
            _Threading.Batch.batch = previous;
        }
    }
}
