namespace Comharte.Utils.Repository.Events;

internal class EventOutboxRepository : IEventOutboxRepository
{
    private readonly DomainDatabaseContext _databaseContext;

    private readonly EventOutboxOptions _options;

    private readonly IExecutionContext _executionContext;

    public EventOutboxRepository(DomainDatabaseContext databaseContext, EventOutboxOptions options, IExecutionContext executionContext)
    {
        _databaseContext = databaseContext;
        _options = options;
        _executionContext = executionContext;
    }

    public void AddEvents<TEventOutbox>(IEnumerable<TEventOutbox> events) 
        where TEventOutbox : EventOutbox
        => _databaseContext.Set<EventOutbox>().AddRange(events);

    public async Task MarkAsFailures(IEnumerable<long> outboxIds)
     => await _databaseContext.Set<EventOutbox>().Where(e => outboxIds.Contains(e.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.ProcessStatusRef, EventOutbox.Status.Failure), _executionContext.CancellationToken);

    public async Task MarkAsPublished(IEnumerable<long> outboxIds)
    {
        if (_options.RemoveEntryOnSuccess)
        {
            await _databaseContext.Set<EventOutbox>().Where(e => outboxIds.Contains(e.Id))
                .ExecuteDeleteAsync(_executionContext.CancellationToken);
        }
        else
        {
            await _databaseContext.Set<EventOutbox>().Where(e => outboxIds.Contains(e.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(e => e.ProcessStatusRef, EventOutbox.Status.Success), _executionContext.CancellationToken);
        }
    }

    public async Task SaveFailures(IEnumerable<EventOutboxFailure> failures)
    {
        _databaseContext.AddRange(failures);
        await _databaseContext.SaveChangesAsync(_executionContext.CancellationToken);
    }
}