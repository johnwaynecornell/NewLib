namespace Lightning.V1;

public class SentinelObject
{
    public string Name;
    public object Value;
    public object? Tag;
    
    public SentinelObject(string Name, object Value, object? Tag = null)
    {
        this.Name = Name;
        this.Value = Value;
        this.Tag = Tag;
    }
}