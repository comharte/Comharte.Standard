namespace Comharte.Utils.AsyncTransit.Routes;

public class AsyncTransitRoute
{
    private readonly int _hashCode;

    public AsyncTransitRoute(string requestType, AsyncTransitRoutePath path)
    {
        RequestType = requestType;
        Path = path;

        _hashCode = HashCode.Combine(RequestType, Path);
    }

    public AsyncTransitRoute(Type requestType, AsyncTransitRoutePath path)
        : this(GetRequestType(requestType), path)
    { }

    public AsyncTransitRoute(object request, AsyncTransitRoutePath path)
        : this(GetRequestType(request), path)
    { }

    public string RequestType { get; private set; }

    public AsyncTransitRoutePath Path { get; private set; }

    public static string GetRequestType(Type type)
        => type.FullName ?? throw new InternalServiceCriticalException("Request type must be provided for Azure Service Bus routes.");

    public static string GetRequestType(object request)
        => GetRequestType(request.GetType());

    public override bool Equals(object? obj)
        => obj is AsyncTransitRoute other && other._hashCode.Equals(_hashCode);

    public override int GetHashCode()
        => _hashCode;
}

public class AsyncTransitRoute<TRequestType> : AsyncTransitRoute
{
    public AsyncTransitRoute(AsyncTransitRoutePath path)
        : base(GetRequestType(), path)
    { }

    public static string GetRequestType()
        => GetRequestType(typeof(TRequestType));
}