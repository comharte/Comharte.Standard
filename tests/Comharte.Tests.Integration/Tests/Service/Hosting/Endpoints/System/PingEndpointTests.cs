namespace Comharte.Tests.Integration.Tests.Service.Hosting.Endpoints.System;

public class PingEndpointTests(MatrixServerFactory serverFactory) : IntegrationTestBase(serverFactory)
{
    [Fact]
    public async Task Ping_Should_Return200()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync(HttpRouting.SystemEndpoint("ping"), Cancellation);
        var responseContent = await response.Content.ReadAsStringAsync(Cancellation);
        var validPingValue = long.TryParse(responseContent, out var ping);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(validPingValue, "Response content is not a valid long integer.");
        Assert.True(ping > 0, "Ping value should be greater than zero.");
    }
}