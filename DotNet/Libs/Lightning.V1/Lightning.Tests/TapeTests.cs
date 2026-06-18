using System;
using System.Collections.Generic;
using System.Linq;
using Lightning.V1;
using Xunit;

namespace Lightning.Tests
{
    public class TapeTests
    {
        // Simple context that just collects a log of what happened.
        private sealed class TestContext
        {
            public readonly List<string> Log = new();
        }

        // Basic step that appends a message to the log and optionally advances.
        private sealed class LogStep : Tape.IStep<TestContext>
        {
            private readonly string _message;
            private readonly bool _advance;

            public LogStep(string message, bool advance = true)
            {
                _message = message ?? throw new ArgumentNullException(nameof(message));
                _advance = advance;
            }

            public bool Execute(Tape<TestContext> tape, TestContext context)
            {
                context.Log.Add(_message);
                return _advance;
            }
        }

        // Step that takes two phases: first call logs phase0 (no advance),
        // second call logs phase1 (then advance).
        private sealed class TwoPhaseStep : Tape.IStep<TestContext>
        {
            private int _phase;

            public bool Execute(Tape<TestContext> tape, TestContext context)
            {
                if (_phase == 0)
                {
                    context.Log.Add("phase0");
                    _phase = 1;
                    return false; // stay on this step
                }

                context.Log.Add("phase1");
                return true; // now move on
            }
        }

        // Step that, on first execution, pushes another step "in front of itself"
        // and stays put. On second execution, logs its own message and advances.
        private sealed class PushThenLogStep : Tape.IStep<TestContext>
        {
            private readonly string _self;
            private readonly string _pushed;
            private bool _hasPushed;

            public PushThenLogStep(string self, string pushed)
            {
                _self = self ?? throw new ArgumentNullException(nameof(self));
                _pushed = pushed ?? throw new ArgumentNullException(nameof(pushed));
            }

            public bool Execute(Tape<TestContext> tape, TestContext context)
            {
                if (!_hasPushed)
                {
                    _hasPushed = true;
                    // Insert a new step before this one, and do NOT advance.
                    tape.Push(new LogStep(_pushed));
                    return false;
                }

                context.Log.Add(_self);
                return true;
            }
        }

        // Step that replaces itself with a sequence of LogStep steps.
        private sealed class ReplaceWithSequenceStep : Tape.IStep<TestContext>
        {
            private readonly string[] _messages;

            public ReplaceWithSequenceStep(params string[] messages)
            {
                _messages = messages ?? Array.Empty<string>();
            }

            public bool Execute(Tape<TestContext> tape, TestContext context)
            {
                var replacement = _messages
                    .Select(m => (Tape.IStep<TestContext>)new LogStep(m))
                    .ToArray();

                tape.ReplaceCurrent(replacement);
                // Don't advance: we want the first replacement step to run next.
                return false;
            }
        }

        // Step that logs and then pops itself from the tape.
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
                tape.Remove(this); // remove this step
                return false;      // cursor now sits at the logical successor
            }
        }

        [Fact]
        public void Run_OnEmptyTape_DoesNothing()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>("EmptyTape");

            tape.Run(ctx);

            Assert.Empty(ctx.Log);
        }

        [Fact]
        public void SimpleSequence_ExecutesInOrder()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>("SimpleSequence");

            tape.AppendAtEnd(new LogStep("A"));
            tape.AppendAtEnd(new LogStep("B"));
            tape.AppendAtEnd(new LogStep("C"));

            tape.Run(ctx);

            Assert.Equal(new[] { "A", "B", "C" }, ctx.Log);
        }

        [Fact]
        public void StepThatReturnsFalse_StaysInPlaceUntilItAdvances()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>("TwoPhase");

            tape.AppendAtEnd(new TwoPhaseStep());

            tape.Run(ctx);

            Assert.Equal(new[] { "phase0", "phase1" }, ctx.Log);
        }

        [Fact]
        public void PushBeforeCurrent_InsertsStepThatRunsBeforeOriginal()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>("PushBeforeCurrent");

            // First step: pushes "X", then logs "A".
            tape.AppendAtEnd(new PushThenLogStep("A", "X"));

            // Second step: simple "B".
            tape.AppendAtEnd(new LogStep("B"));

            tape.Run(ctx);

            // Expected:
            // - First iteration: PushThenLogStep pushes X, returns false.
            // - Second iteration: LogStep("X") runs.
            // - Third iteration: PushThenLogStep logs "A".
            // - Fourth iteration: LogStep("B") runs.
            Assert.Equal(new[] { "X", "A", "B" }, ctx.Log);
        }

        [Fact]
        public void ReplaceCurrent_RewritesSequenceInPlace()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>("ReplaceCurrent");

            // This single step will replace itself with three LogStep steps.
            tape.AppendAtEnd(new ReplaceWithSequenceStep("A", "B", "C"));

            tape.Run(ctx);

            Assert.Equal(new[] { "A", "B", "C" }, ctx.Log);
        }

        [Fact]
        public void PopCurrent_RemovesNodeAndMovesToLogicalSuccessor()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>("PopCurrent");

            tape.AppendAtEnd(new LogStep("Start"));
            tape.AppendAtEnd(new PopSelfStep("Middle"));
            tape.AppendAtEnd(new LogStep("End"));

            tape.Run(ctx);

            // "Middle" logs once; PopCurrent removes that step.
            // Execution then continues at "End".
            Assert.Equal(new[] { "Start", "Middle", "End" }, ctx.Log);
        }
    }
}
