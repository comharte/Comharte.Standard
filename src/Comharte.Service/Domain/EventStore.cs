namespace Comharte.Service.Domain;

public interface IEventStoreConsumer
{
    public bool TryDequeueEvent([MaybeNullWhen(false)] out IEvent eventData);
}

public interface IEventStoreProducer
{
    public void EnqueueEvent<TEvent>(TEvent eventData, EventStoreOrderPriority priority = EventStoreOrderPriority.DEFAULT)
        where TEvent : class, IEvent;
}

public enum EventStoreOrderPriority
{
    HIGH = 10,
    DEFAULT = 20,
    LAST = 30
}

public class EventStore
    : IEventStoreConsumer
    , IEventStoreProducer
{
    private readonly ImmutableDictionary<EventStoreOrderPriority, Queue<IEvent>> _eventQueues;

    public EventStore()
    {
        _eventQueues = Enum.GetValues<EventStoreOrderPriority>().ToImmutableDictionary(priority => priority, _ => new Queue<IEvent>());
    }

    public void EnqueueEvent<TEvent>(TEvent eventData, EventStoreOrderPriority priority = EventStoreOrderPriority.DEFAULT)
        where TEvent : class, IEvent
    {
        _eventQueues[priority].Enqueue(eventData);
    }

    public bool TryDequeueEvent([MaybeNullWhen(false)] out IEvent eventData)
    {
        // Should be refactor to avoid iterating every time over empty priorities
        foreach (var priority in Enum.GetValues<EventStoreOrderPriority>().OrderBy(p => (int)p))
        {
            if (_eventQueues[priority].Count > 0)
            {
                eventData = _eventQueues[priority].Dequeue();
                return true;
            }
        }
        eventData = null;
        return false;
    }
}