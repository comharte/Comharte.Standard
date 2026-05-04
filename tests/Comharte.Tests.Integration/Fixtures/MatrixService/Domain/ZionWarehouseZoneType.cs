namespace Comharte.Tests.Integration.Fixtures.MatrixService.Domain;

internal class ZionWarehouseZoneType : Enumeration
{
    private static readonly ZionWarehouseZoneType _storage = new(Guid.Parse("f0b6a148-a38e-4794-99bd-8a02f4eb3449"), "Storage");
    public static ZionWarehouseZoneType Storage => _storage;

    private static readonly ZionWarehouseZoneType _transfer = new(Guid.Parse("299e62fd-1baf-461f-8637-c409d7e63bae"), "Transfer");
    public static ZionWarehouseZoneType Transfer => _transfer;

    private static readonly ZionWarehouseZoneType _archive = new(Guid.Parse("445c6f84-b5b1-42b5-94fb-44e64f296443"), "Archive");
    public static ZionWarehouseZoneType Archive => _archive;

    public static IReadOnlyCollection<ZionWarehouseZoneType> GetAll()
        => GetAll<ZionWarehouseZoneType>();

    private ZionWarehouseZoneType(Guid globalId, string key) : base(globalId, key)
    { }
}