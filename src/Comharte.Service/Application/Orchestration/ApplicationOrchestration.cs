namespace Comharte.Service.Application.Orchestration;

internal class ApplicationOrchestration
{
    private readonly ITransactionOrchestrator _transaction;

    private readonly IDomainCallbackOrchestration _domainCallback;

    private readonly IMessagingOrchestration _messaging;

    private readonly IIdempotencyOrchestration _idempotency;

    public ApplicationOrchestration(ITransactionOrchestrator transaction,
        IDomainCallbackOrchestration domainCallback,
        IMessagingOrchestration messaging,
        IIdempotencyOrchestration idempotency)
    {
        _transaction = transaction;
        _domainCallback = domainCallback;
        _messaging = messaging;
        _idempotency = idempotency;
    }

    public ITransactionOrchestrator Transaction => _transaction;

    public IDomainCallbackOrchestration DomainCallback => _domainCallback;

    public IMessagingOrchestration Messaging => _messaging;

    public IIdempotencyOrchestration Idempotency => _idempotency;
}