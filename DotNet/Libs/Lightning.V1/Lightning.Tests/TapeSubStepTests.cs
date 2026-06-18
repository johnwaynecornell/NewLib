using Lightning.V1;

namespace Lightning.Tests;
using System;
using System.Collections.Generic;
using Xunit;
using Lightning;

public class TapeSubStepTests
{
    private sealed class TestContext
    {
        public List<string> Log { get; } = new();
    }

    /// <summary>
    /// Simple logging step that just appends a message and advances.
    /// </summary>
    private sealed class LogStep : Tape.IStep<TestContext>
    {
        private readonly string _message;
        public LogStep(string message) => _message = message;

        public bool Execute(Tape<TestContext> tape, TestContext ctx)
        {
            ctx.Log.Add(_message);
            return true; // advance to next step
        }
    }

    /// <summary>
    /// Step that logs and then consumes itself by Pop()'ing.
    /// </summary>
    private sealed class PopSelfStep : Tape.IStep<TestContext>
    {
        private readonly string _message;
        public PopSelfStep(string message) => _message = message;

        public bool Execute(Tape<TestContext> tape, TestContext ctx)
        {
            ctx.Log.Add(_message);
            tape.Remove(this);        // remove this step
            return false;      // orientation already changed by Pop()
        }
    }

    /// <summary>
    /// Parent step:
    ///   Phase 0: logs entry, pushes child steps in front of itself, stays.
    ///   Phase 1: logs exit, pops itself, stays (cursor already moved).
    /// </summary>
    private sealed class ParentWithChildrenStep : Tape.IStep<TestContext>
    {
        private bool _phase1Started;

        public bool Execute(Tape<TestContext> tape, TestContext ctx)
        {
            if (!_phase1Started)
            {
                // Phase 0: log and schedule children.
                ctx.Log.Add("parent-enter");

                // Push children in reverse so they run in desired order:
                // last push executes first.
                tape.Push(new PopSelfStep("child-2"));
                tape.Push(new PopSelfStep("child-1"));

                _phase1Started = true;
                return false; // stay; next iteration will hit child-1
            }

            // Phase 1: after children are done, we get called again.
            ctx.Log.Add("parent-exit");
            tape.Remove(this); // consume parent
            return false;
        }
    }

    [Fact]
    public void Tape_StepsWithSubSteps_RunChildrenBetweenParentPhases()
    {
        var ctx  = new TestContext();
        var tape = new Tape<TestContext>("SubStepsDemo");

        var watchLog = new List<string>();
        using (new Tape.Watch<TestContext>(tape, s => watchLog.Add(s)))
        {
            // Initial layout: [ start, parent, end ]
            tape.AppendAtEnd(new LogStep("start"));
            tape.AppendAtEnd(new ParentWithChildrenStep());
            tape.AppendAtEnd(new LogStep("end"));

            tape.Run(ctx);
        }

        // Expected semantic order:
        //  1. start
        //  2. parent-enter      (phase 0)
        //  3. child-1           (pushed before parent, pops itself)
        //  4. child-2           (pushed before parent, pops itself)
        //  5. parent-exit       (phase 1, then pops itself)
        //  6. end
        Assert.Equal(
            new[]
            {
                "start",
                "parent-enter",
                "child-1",
                "child-2",
                "parent-exit",
                "end"
            },
            ctx.Log
        );

        // Optional sanity checks on TapeWatch output:
        Assert.NotEmpty(watchLog);
        Assert.Contains(watchLog, line => line.Contains("Before #0"));
        Assert.Contains(watchLog, line => line.Contains("Before #1"));
        Assert.Contains(watchLog, line => line.Contains("Before #2"));

        // We didn't consume start/end, so at least those remain on the tape.
        Assert.True(tape.StepCount >= 2);
    }
}
