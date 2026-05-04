namespace Comharte.Tests.Integration.Fixtures.MatrixService.Application.Commands;

internal class ZionWarehouseCreateCommandHandler : ICommandHandler<ZionWarehouseCreateCommand>
{
    private readonly IRepository<ZionWarehouse> _repository;

    public ZionWarehouseCreateCommandHandler(IRepository<ZionWarehouse> repository)
    {
        _repository = repository;
    }

    public async Task<CommandResult> Handle(ZionWarehouseCreateCommand request)
    {
        var uniqueCodeExists = await _repository.Exists(request.UniqueCode);

        var warehouse = ZionWarehouse.Create(request.GlobalId, request.UniqueCode, !uniqueCodeExists, request.DisplayName);

        _repository.Add(warehouse);

        return CommandResult.Success;
    }
}