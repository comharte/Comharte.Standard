namespace Comharte.Tests.Integration.Fixtures.MatrixService.Domain;

internal class ZionWarehouse : AuditableAggregateRootWithId, IIdentifiableEntityWithUniqueCode
{
    private readonly List<ZionWarehouseZone> _zones = [];

    public static ZionWarehouse Create(Guid? globalId, string uniqueCode, bool uniqueCodeIsUnique, string displayName)
        => new()
        {
            Id = 0,
            GlobalId = globalId ?? Guid.NewGuid(),
            UniqueCode = new UniqueCodeGuard(uniqueCode, uniqueCodeIsUnique),
            DisplayName = displayName,
            Status = ZionWarehouseStatus.InitializingZones,
            Audit = new Audit()
        };

    private ZionWarehouse()
    { }

    public string UniqueCode { get; private set; } = null!;

    public string DisplayName { get; private set; } = null!;

    public ZionWarehouseStatus Status { get; private set; } = null!;

    public IReadOnlyCollection<ZionWarehouseZone> Zones => _zones;

    public override void OnChangeCallback(AggregateRootChangeType changeType, string changedBy, DateTime changedAt)
    {
        base.OnChangeCallback(changeType, changedBy, changedAt);

        if (changeType.Equals(AggregateRootChangeType.CREATED))
        {
            Events.EnqueueEvent(new ZionWarehouseCreatedEvent()
            {
                ZionWarehouseGlobalId = GlobalId
            });
        }
    }

    public void InitializeZones()
    {
        Status = ZionWarehouseStatusFlow.ChangeTo(Status, ZionWarehouseStatus.Active);
        _zones.AddRange(Enumeration.GetAll<ZionWarehouseZoneType>().Select(zt => ZionWarehouseZone.Create(this, zt)));
    }
}