namespace Comharte.Core.Http;

public static class HttpRequestMessageExtensions
{
    public static void AddBearerAuthorization(this HttpRequestMessage message, string token)
    {
        message.Headers.Authorization = new AuthenticationHeaderValue(HttpConstants.AuthenticationSchemas.BEARER, token);
    }
}