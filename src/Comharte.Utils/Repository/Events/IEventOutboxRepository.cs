namespace Comharte.Utils.Repository.Events;

public interface IEventOutboxRepository
{
    public void AddEvents<TEventOutbox>(IEnumerable<TEventOutbox> events)
        where TEventOutbox : EventOutbox;

    public Task SaveFailures(IEnumerable<EventOutboxFailure> failures);

    public Task MarkAsPublished(IEnumerable<long> outboxIds);

    public Task MarkAsFailures(IEnumerable<long> outboxIds);
}