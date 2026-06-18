using Xunit;
using System.Collections.Generic;
using Lightning.V1;

namespace Lightning.Tests;

public class TapeWatchExtendedTests
{
    private sealed class TestContext
    {
        public List<string> Log { get; } = new();
    }

    private sealed class LogStep : Tape.IStep<TestContext>
    {
        private readonly string _message;
        public LogStep(string msg) => _message = msg;

        public bool Execute(Tape<TestContext> tape, TestContext ctx)
        {
            ctx.Log.Add($"[{_message}]");
            tape.Remove(this);
            return false;
        }
    }

    private sealed class PopSelfStep : Tape.IStep<TestContext>
    {
        public bool Execute(Tape<TestContext> tape, TestContext ctx)
        {
            ctx.Log.Add("[PopSelf]");
            tape.Remove(this);         // Remove the current step
            return false;       // Do not advance
        }
    }

    [Fact]
    public void TapeWatch_Captures_Push_And_Pop_During_Execution()
    {
        var ctx = new TestContext();
        var tape = new Tape<TestContext>("WatchMutation");

        using var watch = new Tape.Watch<TestContext>(tape, s => ctx.Log.Add(s));

        tape.AppendAtEnd(new LogStep("A"));
        tape.AppendAtEnd(new PopSelfStep());
        tape.AppendAtEnd(new LogStep("B"));

        tape.Run(ctx);

        // Validate BEFORE/AFTER ordering
        Assert.Contains(ctx.Log, x => x.StartsWith("Before #0"));
        Assert.Contains(ctx.Log, x => x.StartsWith("After  #0"));

        Assert.Contains(ctx.Log, x => x.StartsWith("Before #1"));
        Assert.Contains(ctx.Log, x => x.StartsWith("After  #1"));

        Assert.Contains(ctx.Log, x => x.StartsWith("Before #2"));
        Assert.Contains(ctx.Log, x => x.StartsWith("After  #2"));

        // Validate inner LogStep messages
        Assert.Contains("[A]", ctx.Log);
        Assert.Contains("[PopSelf]", ctx.Log);
        Assert.Contains("[B]", ctx.Log);

        // Ensure no mutation corrupted the tape by end
        Assert.Equal(0, tape.StepCount); // all steps popped by flow
    }


    [Fact]
    public void TapeWatch_Observes_EnumeratorStep_Properly()
    {
        var ctx = new TestContext();
        var tape = new Tape<TestContext>("WatchEnumerator");

        using var watch = new Tape.Watch<TestContext>(tape, s => ctx.Log.Add(s));

        tape.AppendAtEnd(new EnumeratorStep<TestContext>((t, c) => RunCoroutine(t, c)));

        tape.Run(ctx);

        // Ensure coroutine logged correctly
        Assert.Contains("[Iter 0]", ctx.Log);
        Assert.Contains("[Iter 1]", ctx.Log);
        Assert.Contains("[Iter 2]", ctx.Log);

        // Tape should be empty afterward
        Assert.True(tape.IsEmpty);
    }

    private IEnumerable<bool> RunCoroutine(Tape<TestContext> tape, TestContext ctx)
    {
        ctx.Log.Add("[Iter 0]");
        yield return false;

        ctx.Log.Add("[Iter 1]");
        yield return false;

        ctx.Log.Add("[Iter 2]");
        
        
        yield break;
    }

    class Payload
    {
        public bool seen = false;
    }

    [Fact]
    public void TapeWatch_Observes_EnumeratorStep_Properly_Resurrection()
    {
        var ctx = new TestContext();
        var tape = new Tape<TestContext>("WatchEnumerator");

        using var watch = new Tape.Watch<TestContext>(tape, s => ctx.Log.Add(s));

        
        
        tape.AppendAtEnd(new EnumeratorStep<TestContext, Payload>(new Payload(), (t, c, p) => RunCoroutine2(t, c, p),false));

        tape.Run(ctx);

        // Ensure coroutine logged correctly
        Assert.Contains("[Iter 0]", ctx.Log);
        Assert.Contains("[Iter 1]", ctx.Log);
        Assert.Contains("[Iter 2]", ctx.Log);
        Assert.Contains("[resurrect]", ctx.Log);

        // Tape should be empty afterward
        Assert.True(tape.IsEmpty);
    }

    private IEnumerable<bool> RunCoroutine2(Tape<TestContext> tape, TestContext ctx, Payload payload)
    {
        if (payload.seen)
        {
            ctx.Log.Add("[resurrect]");
            tape.Remove(tape.CurrentThis);
            yield break;
        }
        
        payload.seen = true;
        
        
        ctx.Log.Add("[Iter 0]");
        yield return false;

        ctx.Log.Add("[Iter 1]");
        yield return false;

        ctx.Log.Add("[Iter 2]");
        
        yield break;
    }
}
