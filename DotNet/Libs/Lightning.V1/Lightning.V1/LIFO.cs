namespace Lightning;

public class LIFO<T> : QuickList<T>
{
    public LIFO() : base()
    {
        
    }
    
    public LIFO(Node Head) : base(Head)
    {
    }

    // Constructor with enumerable source
    public LIFO(IEnumerable<T> Source) : base(Source)
    {
    }

    public QuickList<T>.Node Push(T Value)
    {
        return AddHead(Value);
    }

    public QuickList<T>.Node? Pop()
    {
        return PopNodeHead();
    }
    public T? Value
    {
        get=>Head==null ? default(T) : Head.Value; 
        set => (Head ?? throw new InvalidOperationException("Cannot set value on empty LIFO")).Value = value!;
    }

    public static implicit operator T?(LIFO<T> Input)
    {
        return Input.Value;
    }
}
