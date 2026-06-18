namespace Lightning.V1;

public class Tape
{
    /// <summary>
    /// Optional name or tag for debugging / logging.
    /// </summary>
    public string Name { get; }

    public Tape(string? name = null)
    {
        Name = name ?? "Tape";
    }

    /// <summary>
    /// A single step on a Tape. Execute is allowed to mutate the Tape
    /// (push/pop/replace steps) and returns true if the Tape should advance
    /// to the next step afterwards.
    /// </summary>
    public interface IStep<TContext>
    {
        /// <summary>
        /// Executes this step. Implementations may inspect and mutate the tape.
        /// Return true to advance to the next step, or false to keep the cursor
        /// on this step (e.g., if it scheduled work that should run before it completes).
        /// </summary>
        bool Execute(Tape<TContext> tape, TContext context);
    }
    
    public sealed class Watch<TContext> : IDisposable
    {
        private readonly Action<string> _write;

        public readonly Tape<TContext> Tape;
        public Watch(Tape<TContext> Tape, Action<string> write)
        {
            _write = write ?? throw new ArgumentNullException(nameof(write));
            this.Tape = Tape ?? throw new ArgumentNullException(nameof(Tape));
            
            Tape.OnBeforeStep += OnBeforeStep;
            Tape.OnAfterStep += OnAfterStep;
        }

        public void OnBeforeStep(Tape<TContext> tape, Tape.IStep<TContext> step, TContext context, int iteration)
        {
            _write($"Before #{iteration}: {step.GetType().Name}, Count={tape.StepCount}");
        }

        public void OnAfterStep(Tape<TContext> tape, Tape.IStep<TContext> step, TContext context, int iteration, bool shouldAdvance)
        {
            _write($"After  #{iteration}: advance={shouldAdvance}, IsEnd={tape.IsEnd}, Count={tape.StepCount}");
        }
        
        // In dispose it is critical for the design pattern we remove our handlers
        public void Dispose()
        {
            Tape.OnBeforeStep -= OnBeforeStep;
            Tape.OnAfterStep -= OnAfterStep;
        }
    }
    
}

public sealed class EnumeratorStep<TContext> : Tape.IStep<TContext>
{
    private readonly Func<Tape<TContext>, TContext, IEnumerator<bool>> _factory;
    private readonly bool _autoPop;
    private IEnumerator<bool>? _enumerator;

    public EnumeratorStep(Func<Tape<TContext>, TContext, IEnumerable<bool>> body,
        bool autoPop = true)
    {
        if (body == null) throw new ArgumentNullException(nameof(body));

        // Wrap body in a factory that turns it into an enumerator when first needed
        _factory = (tape, ctx) => body(tape, ctx).GetEnumerator();
        _autoPop = autoPop;
    }

    public bool Execute(Tape<TContext> tape, TContext context)
    {
        // Lazily create the enumerator the first time we’re executed
        _enumerator ??= _factory(tape, context);

        if (!_enumerator.MoveNext())
        {
            _enumerator.Dispose();
            _enumerator = null;

            if (_autoPop)
            {
                var self = tape.CurrentThis;
                if (tape.Current != this) throw new InvalidOperationException("EnumeratorStep cannot remove itself during execution with autoPop true");
                
                if (self != null)
                    tape.Remove(self);
            }
            return false;
        }
        
        // The coroutine decides whether Tape should Advance or stay
        return _enumerator.Current;
    }
}

public sealed class EnumeratorStep<TContext, TState> : Tape.IStep<TContext>
{
    private readonly TState _state;
    private readonly Func<Tape<TContext>, TContext, TState, IEnumerable<bool>> _body;
    private readonly bool _autoPop;
    
    private IEnumerator<bool>? _enumerator;

    public EnumeratorStep(
        TState state,
        Func<Tape<TContext>, TContext, TState, IEnumerable<bool>> body,
        bool autoPop = true)
    {
        _state = state;
        _body = body ?? throw new ArgumentNullException(nameof(body));
        _autoPop = autoPop;
    }

    public bool Execute(Tape<TContext> tape, TContext context)
    {
        _enumerator ??= _body(tape, context, _state).GetEnumerator();

        if (!_enumerator.MoveNext())
        {
            _enumerator.Dispose();
            _enumerator = null;
            
            if (_autoPop)
            {
                var self = tape.CurrentThis;
                if (tape.Current != this) throw new InvalidOperationException("EnumeratorStep cannot remove itself during execution with autoPop true");
                if (self != null)
                    tape.Remove(self);
            }
            return false; // no auto-advance; orientation is controlled by your Push/Pop
        }

        return _enumerator.Current;
    }
}


public sealed class Tape<TContext> : Tape
{
    private readonly QuickList<Tape.IStep<TContext>> _steps;
    private QuickList<Tape.IStep<TContext>>.Cursor _cursor;

    public Action<Tape<TContext>, Tape.IStep<TContext>, TContext, int>? OnBeforeStep;
    public Action<Tape<TContext>, IStep<TContext>, TContext, int, bool>? OnAfterStep;

    
    
    public Tape(string? name = null) : base(name)
    {
        _steps = new QuickList<Tape.IStep<TContext>>();
        _cursor = _steps.NewCursor(QuickList<Tape.IStep<TContext>>.Cursor.Direction.forward);
    }

    //xml documentation that this is not an executable cursor and that mutation must be concidered with care
    /// 
    public QuickList<Tape.IStep<TContext>>.Cursor CloneCursor()
    {
        return _cursor.Clone();
    }
    
    /// <summary>
    /// Number of steps currently on the tape.
    /// </summary>
    public int StepCount => _steps.Count;

    /// <summary>
    /// True if there are no steps on this tape.
    /// </summary>
    public bool IsEmpty => _steps.Empty;

    /// <summary>
    /// The current step under the cursor. Undefined when IsEnd is true.
    /// </summary>
    public Tape.IStep<TContext>? Current => _cursor.Value;

    /// <summary>
    /// True when the cursor is at the logical end (no current step).
    /// </summary>
    public bool IsEnd => _cursor.IsEnd;

    
    /// <summary>
    /// Adds a step at the tail of the tape.
    /// </summary>
    public void AppendAtEnd(Tape.IStep<TContext> step)
    {
        if (step == null) throw new ArgumentNullException(nameof(step));
        _steps.Add(step);

        // If this is the first step, refresh the cursor so Run() starts at it.
        if (_steps.Head != null && _steps.Head == _steps.Tail)
        {
            _cursor = _steps.NewCursor(QuickList<Tape.IStep<TContext>>.Cursor.Direction.forward);
        }
    }
    
    public void Remove(IStep<TContext> step)
    {
        if (step is null) return;

        var node = _steps.FindNode((node) => ReferenceEquals(node.Value, step));
        if (node == null) return;

        _cursor.RemoveNode(node);
    }


    /// <summary>
    /// Pushes a step so that it becomes the next step to be seen by the cursor.
    /// Uses QuickList&lt;T&gt;.Cursor.Push semantics.
    /// </summary>
    public void Push(Tape.IStep<TContext> step)
    {
        if (step == null) throw new ArgumentNullException(nameof(step));
        _cursor.Push(step);
    }

    /// <summary>
    /// Pops the current step and moves the cursor to the logical successor.
    /// Returns the removed step.
    /// </summary>
    public Tape.IStep<TContext> Pop()
    {
        return _cursor.Pop();
    }

    /// <summary>
    /// Replaces the current step with a sequence of steps.
    /// The first step in the sequence will be executed next.
    /// </summary>
    public void ReplaceCurrent(IEnumerable<Tape.IStep<TContext>> replacement)
    {
        if (replacement == null) throw new ArgumentNullException(nameof(replacement));

        // Remove the current step.
        _cursor.Pop();

        // To preserve order with Push(), insert in reverse.
        // E.g., replacement: [A, B, C]
        // Push C, then B, then A → A is next.
        foreach (var step in replacement.Reverse())
        {
            _cursor.Push(step);
        }
    }

    /// <summary>
    /// Resets the cursor to the logical head of the tape.
    /// </summary>
    public void Reset()
    {
        _cursor = _steps.NewCursor(QuickList<Tape.IStep<TContext>>.Cursor.Direction.forward);
    }
    
    private readonly Stack<IStep<TContext>> _currentThis = new();

    public IStep<TContext>? CurrentThis =>
        _currentThis.Count > 0 ? _currentThis.Peek() : null;


    /// <summary>
    /// Runs the tape to completion, or until a step throws.
    /// Each step can mutate the tape; we honor its return value to decide
    /// whether to advance to the next step.
    /// </summary>
    public void Run(TContext context)
    {
        // If the tape is empty, nothing to do.
        if (_steps.Empty)
        {
            return;
        }

        // Ensure cursor starts at head for fresh runs.
        _cursor = _steps.NewCursor(QuickList<IStep<TContext>>.Cursor.Direction.forward);

        int iteration = 0;

        while (!_cursor.IsEnd)
        {
            var step = _cursor.Value;
            if (step == null)
            {
                _cursor.Advance();
                continue;
            }
            
            _currentThis.Push(step);
            try
            {
                OnBeforeStep?.Invoke(this, step, context, iteration);

                bool shouldAdvance = step.Execute(this, context);

                OnAfterStep?.Invoke(this, step, context, iteration, shouldAdvance);

                // Execute may have mutated the tape/cursor (push/pop/replace).
                // Only advance if it explicitly requested it and we are not
                // at end as a result of its changes.
                if (shouldAdvance && !_cursor.IsEnd)
                {
                    _cursor.Advance();
                }

            }
            finally
            {
                _currentThis.Pop();
            }
            
            
            iteration++;

        }
    }
}
