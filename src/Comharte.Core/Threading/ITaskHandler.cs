namespace Comharte.Core.Threading;

public interface ITaskHandler : IDisposable
{
    public string Id { get; } 

    public void Start();

    public void Stop();
}