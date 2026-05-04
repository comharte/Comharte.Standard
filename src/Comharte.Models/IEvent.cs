namespace Comharte.Models;

public interface IEvent;

public interface IEventEnvelope
{
    public IEvent Event { get; }
}