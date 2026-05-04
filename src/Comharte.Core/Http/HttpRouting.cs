namespace Comharte.Core.Http;

public static class HttpRouting
{
    public static string ServiceName<TRequest>()
        => typeof(TRequest).Assembly.GetName().Name?.Replace(".", "-").Replace("Models", "")
            ?? throw new InvalidOperationException("Could not determine service");

    public static string Create<TRequest>()
        => $"/{typeof(TRequest).Name}";

    public static string CreateGateway<TRequest>()
        => $"/{ServiceName<TRequest>()}/{typeof(TRequest).Name}";

    public static string SystemEndpoint(string endpointName)
        => $"/system/{endpointName}";
}