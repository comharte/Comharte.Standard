namespace Comharte.Tests.Integration.Fixtures.MatrixService.Domain;

public class ZionWarehouseStatus : Enumeration
{
    private static readonly ZionWarehouseStatus _initializingZones = new(Guid.Parse("b11ec55b-eb4d-4637-93b0-7443f6cbfb7f"), "InitializingZones")
    {
        IsActive = false
    };

    public static ZionWarehouseStatus InitializingZones => _initializingZones;

    private static readonly ZionWarehouseStatus _active = new(Guid.Parse("5905c9f7-96cb-452a-86da-ee89af0ae31b"), "Active")
    {
        IsActive = true
    };

    public static ZionWarehouseStatus Active => _active;

    private ZionWarehouseStatus(Guid globalId, string key)
        : base(globalId, key)
    { }

    public bool IsActive { get; private init; }
}