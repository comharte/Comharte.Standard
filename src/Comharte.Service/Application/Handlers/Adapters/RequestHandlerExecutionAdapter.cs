namespace Comharte.Service.Application.Handlers.Adapters;

internal class RequestHandlerExecutionAdapter<TRequest, TResult> : IApplicationExecution<TResult>
        where TRequest : IRequest<TResult>
        where TResult : IRequestResult
{
    private readonly IServiceProvider _serviceProvider;

    private readonly TRequest _request;

    public RequestHandlerExecutionAdapter(IServiceProvider serviceProvider, TRequest request)
    {
        _serviceProvider = serviceProvider;
        _request = request;
    }

    public async Task<TResult> Execute()
    {
        var handler = _serviceProvider.GetRequiredService<IRequestHandler<TRequest, TResult>>();
        return await handler.Handle(_request);
    }

    public async Task Validate()
    {
        var validators = _serviceProvider.GetServices<IRequestValidator<TRequest>>();
        await Task.WhenAll(validators.Select(v => v.Validate(_request)));
    }
}