namespace Comharte.Utils.Repository.Events;

public class EventOutbox
{
    public static class Status
    {
        public static readonly byte Enqueued = 0;
        public static readonly byte Pending = 1;
        public static readonly byte Success = 2;
        public static readonly byte Failure = 3;
    }

    public EventOutbox(Guid eventId, string? correlationId, BinaryData? metadata, BinaryData payload)
    {
        CorrelationId = correlationId ?? string.Empty;
        EventId = eventId;
        Metadata = metadata;
        Payload = payload;

        Id = 0;
        ProcessId = Guid.Empty;
        ProcessStatusRef = Status.Enqueued;
        ProcessFailures = 0;
        ProcessDate = DateTime.UtcNow;
    }

    public EventOutbox(string? correlationId, BinaryData? metadata, BinaryData payload)
        : this(Guid.NewGuid(), correlationId, metadata, payload)
    { }

    private EventOutbox()
    { }

    public long Id { get; private set; }

    public Guid ProcessId { get; private set; }

    public byte ProcessStatusRef { get; private set; }

    public int ProcessFailures { get; private set; }

    public DateTime ProcessDate { get; private set; }

    public Guid EventId { get; private set; }

    public string CorrelationId { get; set; } = null!;

    public BinaryData? Metadata { get; protected set; }

    public BinaryData Payload { get; private set; } = null!;

    private void MarkAs(byte status)
    {
        ProcessStatusRef = status;
        ProcessDate = DateTime.UtcNow;
    }

    public void MarkAsPending(Guid processId)
    {
        ProcessId = processId;
        MarkAs(Status.Pending);
    }

    public void MarkAsSuccess()
    {
        MarkAs(Status.Success);
    }

    public void MarkAsFailure()
    {
        MarkAs(Status.Failure);
        ProcessFailures++;
    }
}