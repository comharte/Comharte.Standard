namespace Comharte.Service.Hosting.Endpoints.Routing;

public interface IEndpointRouting
{
    public IEnumerable<string> Methods { get; }

    public string Path { get; }
}