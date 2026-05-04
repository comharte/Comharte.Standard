namespace Comharte.Utils.Repository.StorageGateway;

public interface IStorageGateway
{
    public Task<Guid> OpenTransaction();

    public Task CommitTransaction(Guid transactionKey);

    public Task RollbackTransaction(Guid transactionKey);
}