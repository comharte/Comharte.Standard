namespace Comharte.Core.Http;

public static class HttpConstants
{
    public static class ContentType
    {
        public const string JSON = "application/json";
    }

    public static class AuthenticationSchemas
    {
        public const string BEARER = JwtBearerDefaults.AuthenticationScheme;
    }

    public static class WellKnownHeaders
    {
        public static readonly string[] REQUEST_ID = ["x-request-id", "request-id", "requestid"];

        public static readonly string[] CORRELATION_ID = ["x-correlation-id", "correlation-id", "correlationid"];
    }
}