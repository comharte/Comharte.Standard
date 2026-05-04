namespace Comharte.Tests.Integration.Tests.Matrix;

public class ZionWarehouseStoryTests(MatrixServerFactory serverFactory) : IntegrationTestBase(serverFactory)
{
    [Fact]
    public async Task CreateWarehouse_Succeeds()
    {
        var client = CreateClient();

        var warehouseGlobalId = Guid.NewGuid();
        var warehouseUniqueCode = "TEST-WH-001";
        var warehouseDisplayName = "Test Warehouse";

        var createWarehouseResponse = await client.PostAsJsonAsync(
            HttpRouting.Create<ZionWarehouseCreateCommand>(),
            new ZionWarehouseCreateCommand()
            {
                DisplayName = warehouseDisplayName,
                UniqueCode = warehouseUniqueCode,
                GlobalId = warehouseGlobalId
            },
            Cancellation);

        createWarehouseResponse.EnsureSuccessStatusCode();

        await Task.Delay(TimeSpan.FromSeconds(3));

        var queryWarehouseResponse = await client.GetAsync(
            HttpRouting.Create<ZionWarehouseFindQuery>() + $"?ZionWarehouseGlobalId={warehouseGlobalId}",
            Cancellation);

        queryWarehouseResponse.EnsureSuccessStatusCode();

        var warehouse = await queryWarehouseResponse.Content.ReadFromJsonAsync<ZionWarehouseFindQueryResult>(cancellationToken: Cancellation);

        Assert.NotNull(warehouse);
        Assert.Equal(warehouseGlobalId, warehouse.GlobalId);
        Assert.Equal(warehouseUniqueCode, warehouse.UniqueCode);
        Assert.Equal(warehouseDisplayName, warehouse.DisplayName);
        Assert.Equal("Active", warehouse.Status);
        Assert.True(warehouse.Zones.Count > 0);
    }
}