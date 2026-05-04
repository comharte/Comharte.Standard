namespace Comharte.Tests.Integration.Fixtures.MatrixService.Domain;

internal class ZionWarehouseZone : IAuditableEntity, IIdentifiableEntityWithGlobalId
{
    public static ZionWarehouseZone Create(Guid globalId, ZionWarehouse warehouse, ZionWarehouseZoneType type)
        => new()
        {
            Id = 0,
            GlobalId = globalId,
            ZionWarehouseId = warehouse.Id,
            Type = type,
            Audit = new Audit()
        };

    public static ZionWarehouseZone Create(ZionWarehouse warehouse, ZionWarehouseZoneType type)
        => Create(Guid.NewGuid(), warehouse, type);

    private ZionWarehouseZone()
    { }

    public int Id { get; private set; }

    public Guid GlobalId { get; private set; }

    public int ZionWarehouseId { get; private set; }

    public ZionWarehouseZoneType Type { get; private set; } = null!;

    public Audit Audit { get; private set; } = null!;
}