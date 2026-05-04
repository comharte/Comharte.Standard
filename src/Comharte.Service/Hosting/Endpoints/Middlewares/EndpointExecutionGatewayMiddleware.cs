namespace Comharte.Service.Hosting.Endpoints.Middlewares;

internal static class EndpointExecutionGatewayMiddlewareExtensions
{
    public static IApplicationBuilder UseExecutionGateway(this IApplicationBuilder app)
        => app.UseMiddleware<EndpointExecutionGatewayMiddleware>();
}

internal class EndpointExecutionGatewayMiddleware
{
    private const string EXCEPTION_MESSAGE_FORMAT = "An unexpected error occurred while processing the request. (TraceIdentifier: {TraceIdentifier})";

    private readonly RequestDelegate _next;

    private readonly ILogger<EndpointExecutionGatewayMiddleware> _logger;

    public EndpointExecutionGatewayMiddleware(RequestDelegate next, ILogger<EndpointExecutionGatewayMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext, IApplicationDependencies applicationDependencies)
    {
        try
        {
            var request = HttpRequestWrapper.Create(httpContext);

            httpContext.TraceIdentifier = request.CorrelationId;

            applicationDependencies.ExecutionContext.Initialize(new ExecutionContextInitialization()
            {
                CancellationToken = httpContext.RequestAborted,
                RequestId = request.RequestId,
                CorrelationId = request.CorrelationId,
                TransitType = request.TransitType
            });

            await _next(httpContext);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, EXCEPTION_MESSAGE_FORMAT, httpContext.TraceIdentifier);
            await httpContext.WriteExternalExceptionResponse(ex);
        }
    }
}