namespace Comharte.Tests.Integration.Fixtures.MatrixService.Models.Events;

public record ZionWarehouseCreatedEvent : IEvent
{
    public Guid ZionWarehouseGlobalId { get; init; }
}