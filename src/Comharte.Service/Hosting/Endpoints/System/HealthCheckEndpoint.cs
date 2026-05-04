namespace Comharte.Service.Hosting.Endpoints.System;

internal class HealthCheckEndpoint : IEndpoint
{
    public void AddEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapHealthChecks(HttpRouting.SystemEndpoint("health")).RequireAuthorization(AnonymousPolicy.NAME);
        builder.MapHealthChecks("healthz").RequireAuthorization(AnonymousPolicy.NAME);
    }
}