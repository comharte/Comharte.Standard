namespace Comharte.Core.Threading;

public class TaskHandlerFactoryOptions
{
    internal TaskHandlerFactoryOptions(Action<TaskHandlerFactoryOptions>? builder = null)
    {
        StartImmediately = true;
        UniqueIdentifier = Guid.NewGuid().ToString();

        builder?.Invoke(this);
    }

    public bool StartImmediately { get; set; }

    public string UniqueIdentifier { get; set; }
}