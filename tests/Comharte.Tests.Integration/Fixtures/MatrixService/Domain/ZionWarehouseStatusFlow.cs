namespace Comharte.Tests.Integration.Fixtures.MatrixService.Domain;

internal static class ZionWarehouseStatusFlow
{
    private static readonly Dictionary<ZionWarehouseStatus, List<ZionWarehouseStatus>> _allowedFlows = new()
    {
        { ZionWarehouseStatus.InitializingZones, [ZionWarehouseStatus.Active] },
        { ZionWarehouseStatus.Active, [] }
    };

    public static ZionWarehouseStatus ChangeTo(ZionWarehouseStatus from, ZionWarehouseStatus to)
    {
        if (!_allowedFlows.TryGetValue(from, out var allowedStatuses)
            || !allowedStatuses.Contains(to))
        {
            throw new DomainException("INVALID_STATUS_CHANGE");
        }

        return to;
    }
}