using System;
using System.Collections.Generic;
using Xunit;
using Lightning;
using Lightning.V1;

namespace Lightning.Tests
{
    /// <summary>
    /// Tests for coroutine-style steps using EnumeratorStep{TContext} on Tape.
    /// </summary>
    public class TapeCoroutineTests
    {
        private sealed class TestContext
        {
            public readonly List<string> Log = new();
        }

        /// <summary>
        /// Simple step that just appends a message to the context log and advances.
        /// </summary>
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
                return true; // always advance
            }
        }

        [Fact]
        public void EnumeratorStep_TwoPhase_StaysOnSameStepThenAdvances()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>();

            // Coroutine: first phase logs once and stays put, second phase logs and advances.
            IEnumerable<bool> TwoPhase(Tape<TestContext> t, TestContext c)
            {
                c.Log.Add("phase1");
                yield return false; // stay on this step

                c.Log.Add("phase2");
                yield return true;  // now advance tape cursor
            }

            tape.AppendAtEnd(new EnumeratorStep<TestContext>(TwoPhase));

            tape.Run(ctx);

            Assert.Equal(new[] { "phase1", "phase2" }, ctx.Log);
        }

        [Fact]
        public void EnumeratorStep_CanMutateTapeWithPushBeforeCurrent()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>();

            // Coroutine:
            //  - phase1: log, push an injected step before self, stay.
            //  - phase2: log, advance.
            IEnumerable<bool> Body(Tape<TestContext> t, TestContext c)
            {
                c.Log.Add("outer-start");

                // Insert a new step that will run before we resume phase2.
                t.Push(new LogStep("injected"));
                yield return false; // stay on this step; next Run() iteration will hit injected step

                c.Log.Add("outer-end");
                yield return true; // now move on
            }

            tape.AppendAtEnd(new EnumeratorStep<TestContext>(Body));

            tape.Run(ctx);

            Assert.Equal(new[] { "outer-start", "injected", "outer-end" }, ctx.Log);
        }

        [Fact]
        public void EnumeratorStep_ComposesWithNormalSteps()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>();

            // Simple two-phase coroutine again, for clarity.
            IEnumerable<bool> TwoPhase(Tape<TestContext> t, TestContext c)
            {
                c.Log.Add("phase1");
                yield return false;

                c.Log.Add("phase2");
                yield return true;
            }

            tape.AppendAtEnd(new LogStep("before"));
            tape.AppendAtEnd(new EnumeratorStep<TestContext>(TwoPhase));
            tape.AppendAtEnd(new LogStep("after"));

            tape.Run(ctx);

            Assert.Equal(
                new[] { "before", "phase1", "phase2", "after" },
                ctx.Log
            );
        }
        
         [Fact]
        public void EnumeratorStep_DoesNotConsumeTapeByDefault()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>("NonConsuming");

            IEnumerable<bool> Body(Tape<TestContext> t, TestContext c)
            {
                c.Log.Add("run");
                // Do some work, then just advance once.
                yield return true;
                // End: enumerator will complete; EnumeratorStep will
                // dispose it and request an Advance.
            }

            tape.AppendAtEnd(new EnumeratorStep<TestContext>(Body));

            Assert.Equal(1, tape.StepCount);

            tape.Run(ctx);

            Assert.Equal(new[] { "run" }, ctx.Log);
            // Step is still present; tape was mutated (cursor moved),
            // but not consumed.
            Assert.Equal(1, tape.StepCount);
        }

        [Fact]
        public void EnumeratorStep_CanSelfPopToConsumeItself()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>("SelfPop");

            IEnumerable<bool> ConsumptiveBody(Tape<TestContext> t, TestContext c)
            {
                c.Log.Add("start");

                // No more yields: this enumerator is now complete.
                yield break;
            }

            tape.AppendAtEnd(new EnumeratorStep<TestContext>(ConsumptiveBody));

            Assert.Equal(1, tape.StepCount);

            tape.Run(ctx);

            Assert.Equal(new[] { "start" }, ctx.Log);
            // Step consumed itself by popping; tape now empty.
            Assert.Equal(0, tape.StepCount);
        }

        [Fact]
        public void EnumeratorStep_ComposesWithNormalSteps_AndTapeLengthBehaves()
        {
            var ctx = new TestContext();
            var tape = new Tape<TestContext>("Composition");

            IEnumerable<bool> TwoPhase(Tape<TestContext> t, TestContext c)
            {
                c.Log.Add("phase1");
                yield return false; // stay on this step

                c.Log.Add("phase2");
                yield return true;  // now advance
            }

            tape.AppendAtEnd(new LogStep("before"));
            tape.AppendAtEnd(new EnumeratorStep<TestContext>(TwoPhase));
            tape.AppendAtEnd(new LogStep("after"));

            Assert.Equal(3, tape.StepCount);

            tape.Run(ctx);

            Assert.Equal(
                new[] { "before", "phase1", "phase2", "after" },
                ctx.Log
            );

            // No steps were consumed in this scenario.
            Assert.Equal(3, tape.StepCount);
        }
    }
    
}
