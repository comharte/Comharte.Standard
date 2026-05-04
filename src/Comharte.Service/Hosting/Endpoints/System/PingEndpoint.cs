namespace Comharte.Service.Hosting.Endpoints.System;

internal class PingEndpoint : IEndpoint
{
    public void AddEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapGet(HttpRouting.SystemEndpoint("ping"), async (HttpContext context, ITimeService time) =>
        {
            await context.Response.WriteAsync(time.SystemDate().Ticks.ToString());
        }).RequireAuthorization(AnonymousPolicy.NAME);
    }
}