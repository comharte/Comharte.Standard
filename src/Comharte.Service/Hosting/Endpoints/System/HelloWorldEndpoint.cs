namespace Comharte.Service.Hosting.Endpoints.System;

internal class HelloWorldEndpoint : IEndpoint
{
    public void AddEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapGet(HttpRouting.SystemEndpoint("hello"), async context =>
        {
            await context.Response.WriteAsync("Hello, World!");
        }).RequireAuthorization(AnonymousPolicy.NAME);
    }
}