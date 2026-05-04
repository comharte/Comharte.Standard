namespace Comharte.Core.InitializableComponent;

public interface IInitializableComponent
{
    public Task Initialize(CancellationToken cancellation);
}