namespace Comharte.Tests.Integration.Fixtures.MatrixService.Application.Notifications;

internal class ZionWarehouseCreatedNotificationHandler : INotificationHandler<ZionWarehouseCreatedNotification>
{
    private readonly IRepository<ZionWarehouse> _repository;

    public ZionWarehouseCreatedNotificationHandler(IRepository<ZionWarehouse> repository)
    {
        _repository = repository;
    }

    public async Task Handle(ZionWarehouseCreatedNotification notification)
    {
        var warehouse = await _repository.Single(notification.ZionWarehouseGlobalId);

        warehouse.InitializeZones();
    }
}