namespace Comharte.Tests.Integration.Fixtures.MatrixService.Application.Queries;

internal class ZionWarehouseFindQueryHandler : IQueryHandler<ZionWarehouseFindQuery, ZionWarehouseFindQueryResult>
{
    private readonly IRepository<ZionWarehouse> _repository;

    public ZionWarehouseFindQueryHandler(IRepository<ZionWarehouse> repository)
    {
        _repository = repository;
    }

    public async Task<ZionWarehouseFindQueryResult> Handle(ZionWarehouseFindQuery request)
    {
        var warehouse = await _repository.SingleView(request.ZionWarehouseGlobalId);

        return new ZionWarehouseFindQueryResult
        {
            GlobalId = warehouse.GlobalId,
            UniqueCode = warehouse.UniqueCode,
            DisplayName = warehouse.DisplayName,
            Status = warehouse.Status,
            Zones = warehouse.Zones.ToDictionary(z => z.GlobalId, z => z.Type.Key)
        };
    }
}