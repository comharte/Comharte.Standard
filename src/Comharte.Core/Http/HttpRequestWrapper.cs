namespace Comharte.Core.Http;

public class HttpRequestWrapper
{
    private const string HTTP_REQUEST_WRAPPER_ITEM_KEY = "Comharte.Core.Http.HttpRequestWrapper";

    public const string HTTP_TRANSIT_TYPE = "http-request";

    public static HttpRequestWrapper Create(HttpContext context)
    {
        if (context.Items.TryGetValue(HTTP_REQUEST_WRAPPER_ITEM_KEY, out var contextItem)
            && contextItem is HttpRequestWrapper wrapper)
        {
            return wrapper;
        }

        var newWrapper = new HttpRequestWrapper(context);
        context.Items[HTTP_REQUEST_WRAPPER_ITEM_KEY] = newWrapper;
        return newWrapper;
    }

    private HttpRequestWrapper(HttpContext context)
    {
        RequestId = context.Request.Headers.Where(h => HttpConstants.WellKnownHeaders.REQUEST_ID.Contains(h.Key, StringComparer.OrdinalIgnoreCase))
            .SelectMany(h => h.Value)
            .FirstOrDefault() ?? Guid.NewGuid().ToString();

        CorrelationId = context.Request.Headers.Where(h => HttpConstants.WellKnownHeaders.CORRELATION_ID.Contains(h.Key, StringComparer.OrdinalIgnoreCase))
            .SelectMany(h => h.Value)
            .FirstOrDefault() ?? Guid.NewGuid().ToString();
    }

    public string RequestId { get; private set; }

    public string CorrelationId { get; private set; }

    public string TransitType { get => HTTP_TRANSIT_TYPE; }
}