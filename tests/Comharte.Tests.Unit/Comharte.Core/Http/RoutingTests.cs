namespace Comharte.Tests.Unit.Comharte.Core.Http;

public class RoutingTests
{
    private sealed class TestRequest { }

    [Fact]
    public void ServiceName_ReturnsDefaultServiceName()
    {
        // Act
        var result = HttpRouting.ServiceName<TestRequest>();

        // Assert
        Assert.Equal("Comharte-Tests-Unit", result);
    }

    [Fact]
    public void Create_ReturnsDefaultRouting()
    {
        // Act
        var result = HttpRouting.Create<TestRequest>();

        // Assert
        Assert.Equal("/TestRequest", result);
    }

    [Fact]
    public void CreateGateway_ReturnsDefaultGatewayRoute()
    {
        // Act
        var result = HttpRouting.CreateGateway<TestRequest>();

        // Assert
        Assert.Equal("/Comharte-Tests-Unit/TestRequest", result);
    }
}