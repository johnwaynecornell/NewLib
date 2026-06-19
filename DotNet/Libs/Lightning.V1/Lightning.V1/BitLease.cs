namespace Lightning.V1;

public class BitLease : IDisposable
{
    public IntPtr Data;
    protected Action<BitLease> expire;
        
    public BitLease(IntPtr data, Action<BitLease> expire)
    {
        Data = data;
        this.expire = expire;
    }
        
    public void Dispose()
    {
        expire?.Invoke(this);
        expire = null;
    }
}