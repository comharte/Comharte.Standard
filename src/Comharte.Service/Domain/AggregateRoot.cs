namespace Comharte.Service.Domain;

public enum AggregateRootChangeType
{
    CREATED = 10,
    MODIFIED = 20,
    DELETED = 30,
}

public interface IAggregateRoot
    : IIdentifiableEntityWithGlobalId
{
    public IEventStoreConsumer Events { get; }

    public void OnChangeCallback(AggregateRootChangeType changeType, string changedBy, DateTime changedAt);
}

public class AggregateRoot : IAggregateRoot
{
    private readonly EventStore _eventStore;

    private bool _entityChangedEventEnabled;

    private Type? _entityChangedEventSerializerType;

    public AggregateRoot()
    {
        GlobalId = Guid.Empty;
        _eventStore = new();
        _entityChangedEventEnabled = false;
        _entityChangedEventSerializerType = null;
    }

    public virtual Guid GlobalId { get; protected set; }

    protected IEventStoreProducer Events { get => _eventStore; }

    IEventStoreConsumer IAggregateRoot.Events => _eventStore;

    protected void EnableChangeEvent()
        => _entityChangedEventEnabled = true;

    protected void EnableChangeEvent<SerializerType>()
    {
        _entityChangedEventSerializerType = typeof(SerializerType);
        EnableChangeEvent();
    }

    public virtual void OnChangeCallback(AggregateRootChangeType changeType, string changedBy, DateTime changedAt)
    {
        if (_entityChangedEventEnabled)
        {
            _eventStore.EnqueueEvent(new EntityChangedEvent
            {
                EntityType = _entityChangedEventSerializerType?.FullName ?? GetType().FullName ?? GetType().Name,
                EntityGlobalId = GlobalId,
                ChangeType = changeType switch
                {
                    AggregateRootChangeType.CREATED => EntityChangeType.CREATED,
                    AggregateRootChangeType.MODIFIED => EntityChangeType.MODIFIED,
                    AggregateRootChangeType.DELETED => EntityChangeType.DELETED,
                    _ => EntityChangeType.UNKNOWN
                }
            });
        }
    }
}

public class AggregateRootWithId : AggregateRoot, IIdentifiableEntityWithId
{
    public virtual int Id { get; private set; }
}

public class AuditableAggregateRoot : AggregateRoot, IAuditableEntity
{
    public Audit Audit { get; protected set; } = null!;
}

public class AuditableAggregateRootWithId : AuditableAggregateRoot, IIdentifiableEntityWithId
{
    public virtual int Id { get; protected set; }
}