namespace Comharte.Service.Hosting.Endpoints.Middlewares;

internal static class EndpointIdentityMiddlewareExtensions
{
    public static IApplicationBuilder UseIdentity(this IApplicationBuilder app)
        => app.UseMiddleware<EndpointIdentityMiddleware>();
}

internal class EndpointIdentityMiddleware
{
    private readonly RequestDelegate _next;

    public EndpointIdentityMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext, IApplicationDependencies applicationDependencies)
    {
        applicationDependencies.Identity.TryAuthenticate(httpContext.User);

        await _next(httpContext);
    }
}