namespace Lightning.V1;

public class DisposeFrame: IDisposable
{
    public object? Parameter { get; }
    public Action<object> DisposeAction { get; }
    
    public DisposeFrame(object parameter, Action<object> disposeAction)
    {
        this.Parameter = parameter;
        this.DisposeAction = disposeAction;
    }
    
    public void Dispose()
    {
        DisposeAction(Parameter);
        ;
    }
}