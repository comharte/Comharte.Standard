namespace Comharte.Service.Application.Orchestration;

public interface IMessagingOrchestration
{
    public void SaveEvents(bool withPublish);

    public Task PublishEvents();
}

internal class MessagingOrchestration
    : IMessagingOrchestration
{
    private readonly Guid _publishProcessId = Guid.NewGuid();

    private readonly Queue<MessagingObject> _messages = [];

    private readonly IEntityTracker _entityTracker;

    private readonly IExecutionContext _executionContext;

    private readonly IEventOutboxRepository _repository;

    private readonly IAsyncTransitDispatcher _asyncTransit;

    private bool _withPublish = true;

    public MessagingOrchestration(IEntityTracker entityTracker,
        IExecutionContext executionContext,
        IEventOutboxRepository repository,
        IAsyncTransitDispatcher asyncTransit)
    {
        _entityTracker = entityTracker;
        _executionContext = executionContext;
        _repository = repository;
        _asyncTransit = asyncTransit;
    }

    public async Task PublishEvents()
    {
        //This should be delegate to background process
        //Publishing events on request processing carries the risk of cancellation being called before repository updates success status
        if (_withPublish)
        {
            var results = await _asyncTransit.TrySend<long, MessagingObject>(_messages, CancellationToken.None);

            await _repository.MarkAsPublished(results.Successes);
            await _repository.MarkAsFailures(results.CriticalFailures);
            await _repository.SaveFailures(results.FailuresDetails
                .Select(f => EventOutboxFailure.Create(f.Key, f.GetPathDetails(), f.Reason)));
        }
    }

    public void SaveEvents(bool withPublish = true)
    {
        _withPublish = withPublish;

        foreach (var aggregateRoot in _entityTracker.GetEntities<IAggregateRoot>())
        {
            while (aggregateRoot.Events.TryDequeueEvent(out var eventData))
            {
                _messages.Enqueue(new MessagingObject(_executionContext.ToAsyncTransitMetadata(eventData), eventData)
                    .SetStatus(_publishProcessId, _withPublish));
            }
        }

        _repository.AddEvents(_messages);
    }
}

internal class MessagingObject : EventOutbox, IAsyncTransitRequest<long>
{
    private readonly AsyncTransitMetadata _metadata;

    public MessagingObject(AsyncTransitMetadata metadata, object eventData)
        : base(Guid.Parse(metadata.TransitId),
            metadata.CorrelationId,
            BinaryData.FromObjectAsJson(metadata),
            BinaryData.FromObjectAsJson(eventData))
    {
        _metadata = metadata;
    }

    public MessagingObject SetStatus(Guid processId, bool withPublish)
    {
        if (withPublish)
        {
            MarkAsPending(processId);
        }

        return this;
    }

    long IAsyncTransitRequest<long>.Key => Id;

    AsyncTransitMetadata IAsyncTransitRequest.Metadata => _metadata;
}