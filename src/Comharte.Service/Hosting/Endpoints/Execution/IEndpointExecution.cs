namespace Comharte.Service.Hosting.Endpoints.Execution;

public interface IEndpointExecution
{
    Delegate Handler { get; }
}