namespace Comharte.Service.Hosting.Endpoints.Routing;

internal class EndpointRouting<TApplicationRequest> : IEndpointRouting
    where TApplicationRequest : class, IRequest
{
    private readonly ImmutableArray<string> _methods = [];

    private readonly string _path;

    public EndpointRouting(IEnumerable<string>? additionalMethods = null)
    {
        var methods = new List<string>(additionalMethods ?? []);

        if (typeof(TApplicationRequest).IsAssignableTo(typeof(ICommand)))
        {
            methods.Add(HttpMethods.Post.ToString());
        }

        if (typeof(TApplicationRequest).IsAssignableTo(typeof(IQuery)))
        {
            methods.Add(HttpMethods.Get.ToString());
        }

        _methods = [.. methods.Distinct()];
        _path = HttpRouting.Create<TApplicationRequest>();
    }

    public EndpointRouting()
        : this([]) { }

    public IEnumerable<string> Methods => _methods;

    public string Path => _path;
}