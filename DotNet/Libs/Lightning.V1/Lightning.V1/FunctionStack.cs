namespace Lightning;

public class FunctionStack
{
    public delegate bool stack_call(FunctionStack stack, object parameters);

    public class Entry
    {
        public object call;
        public object parameters;

        public Entry(object call, object parameters)
        {
            this.call = call;
            this.parameters = parameters;
        }
    }

    public class StatusObject
    {
        public bool Success;
    }
    
    public class State
    { 
        public FunctionStack fs;
        public QuickList<Entry> contents = new QuickList<Entry>();
        // The Out field is left intentionaly null for performance and if used should be initialized on state enter
        public QuickList<object>? Out = null;
        public Object? User = null;
        public Object? ctx = null;
        
        public State()
        {
            
        }
        
        public State(QuickList<object>? Out, Object? User, Object? ctx)
        {
            this.Out = Out;
            this.User = User;
            this.ctx = ctx;
        }
        
    }
    
    public ValueStack<State> stateStack = new();
    
    public State? state => (State) stateStack;
    
    public QuickList<Entry> contents => stateStack.Value.contents;
    
    public delegate bool Handler(FunctionStack stack, object obj, object parameters,  FunctionStack.StatusObject status);
    public delegate bool Handler<T>(FunctionStack stack, T obj, Dictionary<string, object> parameters,  FunctionStack.StatusObject status);
    //public delegate bool HandlerObj(FunctionStack stack, object obj, object? parameters, StatusObject status);
    public delegate bool HandlerObj<T>(FunctionStack stack, T obj, object? parameters, StatusObject status);


    public virtual QuickList<HandlerEntry> handlers
    {
        get;
        set;
    } = new QuickList<HandlerEntry>();

    public FunctionStack()
    {
    }

    public Func<FunctionStack, object, object, bool> OnAdd = (fstack, o, p) => false;

    public virtual void _add(object parameters, object o)
    {
        Entry e = new Entry(o, parameters);
        contents.AddHead(e);
        
    }
    public virtual void add(object parameters, object o)
    {
        if (!OnAdd(this, parameters, o))
        {
            _add( parameters, o);
        }
    }

    public virtual void add_objects(object parameters, params object[] values)
    {
        for (int i=values.Length-1; i>=0; i--)
        {
            object o = values[i];
            add(parameters, o);
        }
    }

    public virtual void add_range(object parameters, IEnumerable<object> values)
    {
        foreach (object o in values.Reverse())
        {
            add(parameters, o);
        }
    }

    public virtual void add_seq(object parameters, params object[] values)
    {
        for (int i=0; i<values.Length; i++)
        {
            add(parameters, values[i]);
        }
    }

    public virtual void add_seq_range(object parameters, IEnumerable<object> values)
    {
        foreach (object o in values)
        {
            add(parameters, o);
        }
    }
    
    public class StateScope : IDisposable
    {
        public FunctionStack fs;
        public State state;
        
        public StateScope(FunctionStack fs, State state)
        {
            this.fs = fs;
            state.fs = fs;
            this.state = state;
            
            fs.stateStack.Enter(state);
        }
        
        public void Dispose()
        {
            fs.stateStack.Leave();
        }
    }
    
    public StateScope stateScope(State state)
    {
        return new StateScope(this, state);
    }

    public virtual bool process()
    {
        if (stateStack.Empty)
            throw new ArgumentException(
                "state has not been entered. try using (stateScope(...FunctionStack.State object ...))");
        
        while (contents.Head != null)
        {
            Entry E = contents.PopHead()!;
            StatusObject so = new StatusObject();
            bool accepted = Handle(E, so);
            if (!(accepted && so.Success))
            {
                object o = E.call;
                Type t = o == null ? typeof(object) : o.GetType();

                throw new ArgumentException(
                    $"FunctionStack: {t.FullName} --> {(E.call == null ? "null" : E.call)} unhandled");
                //contents.AddHead(E);
                return false;
            }
        }
    

        return true;
    }

    public class HandlerEntry
    {
        public Handler? handle;

        public HandlerEntry()
        {
            handle = null;
        }

        public HandlerEntry(Handler handle)
        {
            this.handle = handle;
        }

        public virtual bool predicated(object? o)
        {
            return true;
        }
    }

    public class HandlerEntry<T> : HandlerEntry
    {
        public Predicate<T>? predicate;

        public override bool predicated(object? o)
        {
            if (predicate == null) return o is T;
            
            if ( (typeof(T) == typeof(object) && o == null) || o is T) return predicate((T)o!);
            
            return false;
        }
        
        public HandlerEntry(Predicate<T> predicate, Handler<T> handler) : base()
        {
            this.predicate = predicate;
            this.handle = new FunctionStack.Handler(
                (FunctionStack stack, object o, object parameters,
                    FunctionStack.StatusObject status) =>
                {
                    return handler(stack, (T)o, (Dictionary<string,object>) parameters, status);
                });
        }
    }
    
    public class HandlerObjEntry<T> : HandlerEntry
    {
        public Predicate<T>? predicate;

        public override bool predicated(object? o)
        {
            if (predicate == null) return o is T;
            
            if ( (typeof(T) == typeof(object) && o == null) || o is T) return predicate((T)o!);
            
            return false;
        }
        
        public HandlerObjEntry(Predicate<T> predicate, HandlerObj<T> handler) : base()
        {
            this.predicate = predicate;
            this.handle = new FunctionStack.Handler(
                (FunctionStack stack, object o, object parameters,
                    FunctionStack.StatusObject status) =>
                {
                    return handler(stack, (T)o, parameters, status);
                });
        }
    }
    
    public virtual void AddHandler(Handler handle)
    {
        handlers.AddHead(new HandlerEntry(handle));
    }

    public virtual void AddHandler<T>(Predicate<T> predicate, Handler<T> handler)
    {
        handlers.AddHead(new HandlerEntry<T>(predicate, handler));
    }
    
    public virtual void AddHandlerObj<T>(Predicate<T> predicate, HandlerObj<T> handler)
    {
        handlers.AddHead(new HandlerObjEntry<T>(predicate, handler));
    }

    protected object? _entries_object = null;
    protected QuickList<HandlerEntry>? _entries = null;

    public QuickList<HandlerEntry> GetEntries(object entries_object)
    {
        if (_entries == null || _entries_object != entries_object)
        {
            _entries = new QuickList<HandlerEntry>();
            _entries_object = entries_object; 
        
            foreach (HandlerEntry entry in handlers)
            {
                if (entry.predicated(_entries_object)) _entries.Add(entry);
            }
        }

        return _entries;
    }
    
    public virtual bool Handle(Entry E, FunctionStack.StatusObject status)
    {
        if (E == null) return false;

        if (E.call is stack_call)
        {
            status.Success = (E.call as stack_call)!(this, E.parameters);
            return true;
        }

        QuickList<HandlerEntry> entries = GetEntries(E.call);
        return HandleEntries(this, E, entries, status);
    }

    public delegate bool HandleEntriesDelegate(FunctionStack functionStack, Entry E, QuickList<HandlerEntry> entries, StatusObject status);

    public HandleEntriesDelegate HandleEntries = _HandleEntries;
    
    public static bool _HandleEntries(FunctionStack functionStack, Entry E, QuickList<HandlerEntry> entries, StatusObject status)
    {
        foreach (HandlerEntry entry in entries)
        {
            if (functionStack.Dispatch(functionStack, E, entry, status)) return true;
        }
        
        return false;
    }

    public delegate bool DispatchDelegate(FunctionStack functionStack, Entry E, HandlerEntry entry, StatusObject status);

    public DispatchDelegate Dispatch = _Dispatch;
    
    public static bool _Dispatch(FunctionStack functionStack, Entry E, HandlerEntry entry, StatusObject status)
    {
        return entry.handle!(functionStack, E.call, E.parameters, status);
    }
}

