namespace Comharte.Tests.Integration.Fixtures.MatrixService.Hosting.Endpoints;

internal class ZionWarehouseEndpoints : EndpointsCollection
{
    public ZionWarehouseEndpoints()
        : base(BasicRolePolicy.NAME)
    {
        AddEndpointCommandBuilder<ZionWarehouseCreateCommand>();
        AddEndpointQueryBuilder<ZionWarehouseFindQuery, ZionWarehouseFindQueryResult>();
    }
}