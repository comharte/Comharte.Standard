namespace Comharte.Service.Application.Orchestration;

internal interface ITransactionOrchestrator
{
    public Task InitializeTransaction(bool suppressTransaction);

    public Task CompleteTransaction(Exception ex);

    public Task CompleteTransaction();
}

internal class TransactionOrchestrator : ITransactionOrchestrator
{
    private readonly IStorageGateway _storageGateway;

    private bool _suppressTransaction;

    private bool _transactionCompleted;

    private Guid _transactionKey;

    public TransactionOrchestrator(IStorageGateway storageGateway)
    {
        _transactionKey = Guid.Empty;
        _storageGateway = storageGateway;
    }

    public async Task CompleteTransaction(Exception? ex)
    {
        if (_suppressTransaction || _transactionCompleted)
        {
            return;
        }
        else if (ex == null || ex.IsTransactional())
        {
            await _storageGateway.CommitTransaction(_transactionKey);
        }
        else
        {
            await _storageGateway.RollbackTransaction(_transactionKey);
        }

        _transactionCompleted = true;
    }

    public async Task CompleteTransaction()
        => await CompleteTransaction(null);

    public async Task InitializeTransaction(bool suppressTransaction)
    {
        _suppressTransaction = suppressTransaction;

        if (suppressTransaction)
        {
            return;
        }

        _transactionKey = await _storageGateway.OpenTransaction();
    }
}