namespace Comharte.Utils.HttpClients;

internal class HttpClientsDelegatingHandlerRegistration
{
    private readonly IServiceCollection _services;

    private readonly Dictionary<string, Queue<Action<IHttpClientBuilder>>> _dedicatedClientBuilders = [];

    private readonly Queue<Action<IHttpClientBuilder>> _globalClientBuilders = [];

    public HttpClientsDelegatingHandlerRegistration(IServiceCollection services)
    {
        _services = services;
    }

    private void EnqueueClientBuilder(Action<IHttpClientBuilder> builder, string? clientKey = null)
    {
        if (string.IsNullOrWhiteSpace(clientKey))
        {
            _globalClientBuilders.Enqueue(builder);
            return;
        }

        if (!_dedicatedClientBuilders.TryGetValue(clientKey, out var clientBuilders))
        {
            clientBuilders = new Queue<Action<IHttpClientBuilder>>();
            _dedicatedClientBuilders[clientKey] = clientBuilders;
        }

        clientBuilders.Enqueue(builder);
    }

    public void AddDelegatingHandler<THandler>(string? dedicatedClient = null)
        where THandler : DelegatingHandler
    {
        _services.TryAddTransient<THandler>();
        EnqueueClientBuilder(builder => builder.AddHttpMessageHandler<THandler>(), dedicatedClient);
    }

    public void AddDelegatingHandler<THandler>(Func<THandler> handlerFactory, string? dedicatedClient = null)
        where THandler : DelegatingHandler
    {
        EnqueueClientBuilder(builder => builder.AddHttpMessageHandler(handlerFactory), dedicatedClient);
    }

    public Queue<Action<IHttpClientBuilder>> GetDedicatedClientBuilders(string clientKey)
        => _dedicatedClientBuilders.TryGetValue(clientKey, out var builders) ? builders : new Queue<Action<IHttpClientBuilder>>();

    public Queue<Action<IHttpClientBuilder>> GetGlobalClientBuilders()
        => new(_globalClientBuilders);
}