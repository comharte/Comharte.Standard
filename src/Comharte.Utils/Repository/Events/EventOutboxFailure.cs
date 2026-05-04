namespace Comharte.Utils.Repository.Events;

public class EventOutboxFailure
{
    public static EventOutboxFailure Create(long outboxId, string pathDetails, string reason)
        => new EventOutboxFailure(0, outboxId, pathDetails, reason);

    private EventOutboxFailure(long id, long outboxId, string pathDetails, string reason)
    {
        Id = id;
        OutboxId = outboxId;
        PathDetails = pathDetails;
        Reason = reason;
    }

    public long Id { get; private set; }

    public long OutboxId { get; private set; }

    public string PathDetails { get; private set; } = null!;

    public string Reason { get; private set; } = null!;
}