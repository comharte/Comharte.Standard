namespace Comharte.Models.Events;

public record EntityChangedEvent : IEvent
{
    public required string EntityType { get; init; }

    public required Guid EntityGlobalId { get; init; }

    public required EntityChangeType ChangeType { get; init; }

    public BinaryData? Object { get; init; }
}

public enum EntityChangeType
{
    UNKNOWN = 0,
    CREATED = 10,
    MODIFIED = 20,
    DELETED = 30,
}