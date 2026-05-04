namespace Comharte.Core.Http;

public static class HttpExtensions
{
    public static async Task WriteExternalExceptionResponse(this HttpContext httpContext, Exception ex)
    {
        var externalException = HttpExternalException.Create(ex);

        httpContext.Response.ContentType = HttpConstants.ContentType.JSON;
        httpContext.Response.StatusCode = externalException.StatusCode;

        await httpContext.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            Message = externalException.ExternalMessage,
            Parameters = externalException.ExternalParameters,
            TraceIdentifier = httpContext.TraceIdentifier
        }));
    }
}