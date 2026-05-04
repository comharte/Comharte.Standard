namespace Comharte.Models;

public interface ICommand : IRequest<CommandResult>;

public class CommandResult : IRequestResult
{
    public static implicit operator Task<CommandResult>(CommandResult _) => SuccessTask;

    public static readonly Task<CommandResult> SuccessTask = Task.FromResult(new CommandResult());

    public static readonly CommandResult Success = new();
}