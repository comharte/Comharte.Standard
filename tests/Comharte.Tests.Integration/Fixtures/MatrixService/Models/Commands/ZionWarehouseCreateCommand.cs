namespace Comharte.Tests.Integration.Fixtures.MatrixService.Models.Commands;

public record ZionWarehouseCreateCommand : ICommand
{
    public Guid? GlobalId { get; init; }

    public string UniqueCode { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;
}