using System;
using System.Collections.Generic;
using Xunit;
using Lightning;
using Lightning.V1;

namespace Lightning.Tests
{
    public class TapeWatchTests
    {
        private sealed class TestContext
        {
            public readonly List<string> Log = new();
        }

        private sealed class LogStep : Tape.IStep<TestContext>
        {
            private readonly string _message;

            public LogStep(string message)
            {
                _message = message ?? throw new ArgumentNullException(nameof(message));
            }

            public bool Execute(Tape<TestContext> tape, TestContext context)
            {
                context.Log.Add(_message);
                return true; // non-consuming in this test; let TapeWatch show the flow
            }
        }

        /// <summary>
        /// A step that logs and then consumes itself by popping from the tape.
        /// This is useful to see how TapeWatch behaves as the tape shrinks.
        /// </summary>
        private sealed class PopSelfStep : Tape.IStep<TestContext>
        {
            private readonly string _message;

            public PopSelfStep(string message)
            {
                _message = message ?? throw new ArgumentNullException(nameof(message));
            }

            public bool Execute(Tape<TestContext> tape, TestContext context)
            {
                context.Log.Add(_message);
                tape.Remove(this);       // remove this step
                return false;     // do not auto-advance; orientation already changed
            }
        }

        [Fact]
        public void TapeWatch_SeesBeforeAndAfterForEachStep()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>("WatchBasic");

            // Route TapeWatch output into the context log for easy inspection.
            using (new Tape.Watch<TestContext>(tape, s => ctx.Log.Add(s)))
            {


                tape.AppendAtEnd(new LogStep("A"));
                tape.AppendAtEnd(new LogStep("B"));

                Assert.Equal(2, tape.StepCount);

                tape.Run(ctx);

                // We expect:
                //  - 2 steps
                //  - For each: Before + After → 4 watch messages
                //  - Plus the step-level log entries ("A", "B")
                // Total entries in ctx.Log: 2 (steps) + 4 (watch) = 6.
                Assert.Equal(6, ctx.Log.Count);

                // Sanity checks on content:
                Assert.Contains(ctx.Log, line => line.Contains("Before #0") && line.Contains("LogStep"));
                Assert.Contains(ctx.Log, line => line.Contains("After  #0"));
                Assert.Contains(ctx.Log, line => line.Contains("Before #1"));
                Assert.Contains(ctx.Log, line => line.Contains("After  #1"));

                // Step count is unchanged in this test (no Pop).
                Assert.Equal(2, tape.StepCount);
            }
        }

        [Fact]
        public void TapeWatch_LogsStepCountAsStepsArePopped()
        {
            var ctx = new TestContext();
            var watchLog = new List<string>();
            var tape = new Tape<TestContext>("WatchPop");

            using (new Tape.Watch<TestContext>(tape, s => watchLog.Add(s)))
            {

                tape.AppendAtEnd(new PopSelfStep("first"));
                tape.AppendAtEnd(new PopSelfStep("second"));

                Assert.Equal(2, tape.StepCount);

                tape.Run(ctx);

                Assert.Equal(new[] { "first", "second" }, ctx.Log);
                Assert.Equal(0, tape.StepCount);

                // We expect to see Count drop from 2 → 1 → 0 in watch output.
                // Exact formatting comes from TapeWatch; we just assert the substrings.
                Assert.Contains(watchLog, line => line.Contains("Before #0") && line.Contains("Count=2"));
                Assert.Contains(watchLog, line => line.Contains("After  #0") && line.Contains("Count=1"));
                Assert.Contains(watchLog, line => line.Contains("Before #1") && line.Contains("Count=1"));
                Assert.Contains(watchLog, line => line.Contains("After  #1") && line.Contains("Count=0"));
            }
        }

        [Fact]
        public void TapeWatch_ReflectsIsEndFlagAtCompletion()
        {
            var ctx = new TestContext();
            var watchLog = new List<string>();
            var tape = new Tape<TestContext>("WatchIsEnd");

            using (new Tape.Watch<TestContext>(tape, s => watchLog.Add(s)))
            {

                // Single self-popping step
                tape.AppendAtEnd(new PopSelfStep("only"));

                tape.Run(ctx);

                Assert.Equal(new[] { "only" }, ctx.Log);
                Assert.Equal(0, tape.StepCount);

                // Find the last "After" log and ensure IsEnd=True is reflected.
                var lastAfter = watchLog.FindLast(line => line.StartsWith("After"));
                Assert.NotNull(lastAfter);
                Assert.Contains("IsEnd=True", lastAfter);
            }
        }
    }
}
