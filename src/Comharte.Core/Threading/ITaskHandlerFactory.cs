namespace Comharte.Core.Threading;

public interface ITaskHandlerFactory
{
    public bool Exists(string uniqueIdentifier);

    ITaskHandler CreateWorkerInterval(Func<CancellationToken, Task> action, TimeSpan interval, Action<TaskHandlerFactoryOptions>? optionsBuilder = null);

    ITaskHandler CreateFireAndForget(Func<CancellationToken, Task> action, Action<TaskHandlerFactoryOptions>? optionsBuilder = null);

    ITaskHandler CreateFireAndForgetIfNotExists(Func<CancellationToken, Task> action, Action<TaskHandlerFactoryOptions>? optionsBuilder = null);
}