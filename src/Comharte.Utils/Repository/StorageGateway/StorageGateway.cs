namespace Comharte.Utils.Repository.StorageGateway;

internal class StorageGateway : IStorageGateway
{
    private enum TransactionState
    {
        Uninitialized,
        Initialized,
        Completed
    }

    private readonly DomainDatabaseContext _databaseContext;

    private readonly IExecutionContext _executionContext;

    private readonly object _transactionLock = new();

    private readonly Guid _transactionKey;

    private TransactionState _transactionState;

    public StorageGateway(DomainDatabaseContext databaseContext,
        IExecutionContext executionContext)
    {
        _transactionKey = Guid.NewGuid();
        _transactionState = TransactionState.Uninitialized;
        _databaseContext = databaseContext;
        _executionContext = executionContext;
    }

    private void ChangeTransactionState(Guid transactionKey, TransactionState fromState, TransactionState toState)
    {
        lock (_transactionLock)
        {
            if (!_transactionKey.Equals(transactionKey))
            {
                throw new InternalServiceCriticalException("Invalid transaction key.");
            }
            if (!_transactionState.Equals(fromState))
            {
                throw new InternalServiceCriticalException($"Transaction is not in the expected state: {fromState}.");
            }
            _transactionState = toState;
        }
    }

    public async Task<Guid> OpenTransaction()
    {
        ChangeTransactionState(_transactionKey, TransactionState.Uninitialized, TransactionState.Initialized);
        await _databaseContext.Database.BeginTransactionAsync(_executionContext.CancellationToken);
        return _transactionKey;
    }

    public async Task CommitTransaction(Guid transactionKey)
    {
        ChangeTransactionState(transactionKey, TransactionState.Initialized, TransactionState.Completed);
        await _databaseContext.SaveChangesAsync(_executionContext.CancellationToken);
        await _databaseContext.Database.CommitTransactionAsync(_executionContext.CancellationToken);
    }

    public async Task RollbackTransaction(Guid transactionKey)
    {
        ChangeTransactionState(transactionKey, TransactionState.Initialized, TransactionState.Completed);
        await _databaseContext.Database.RollbackTransactionAsync(_executionContext.CancellationToken);
    }
}