namespace Comharte.Service.Application.Handlers;

public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, CommandResult>
    where TCommand : ICommand;