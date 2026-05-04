namespace Comharte.Tests.Integration.Fixtures.MatrixService.Models.Queries;

public record ZionWarehouseFindQuery : IQuery<ZionWarehouseFindQueryResult>
{
    public Guid ZionWarehouseGlobalId { get; init; }
}

public record ZionWarehouseFindQueryResult : IQueryResult
{
    public Guid GlobalId { get; init; }

    public string UniqueCode { get; init; } = null!;

    public string DisplayName { get; init; } = null!;

    public string Status { get; init; } = null!;

    public Dictionary<Guid, string> Zones { get; init; } = null!;
}