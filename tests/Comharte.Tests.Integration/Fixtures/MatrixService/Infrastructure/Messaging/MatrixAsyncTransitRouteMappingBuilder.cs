namespace Comharte.Tests.Integration.Fixtures.MatrixService.Infrastructure.Messaging;

internal class MatrixAsyncTransitRouteMappingBuilder : AsyncTransitRouteMappingBuilder
{
    public MatrixAsyncTransitRouteMappingBuilder()
    {
        Add<ZionWarehouseCreatedEvent>(AsyncTransitRouteType.AZURE_SERVICE_BUS, AsyncTransitWellKnownPath.INTERNAL_PROCESSING);
    }
}