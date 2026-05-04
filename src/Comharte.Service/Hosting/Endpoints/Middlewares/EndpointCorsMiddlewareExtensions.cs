namespace Comharte.Service.Hosting.Endpoints.Middlewares;

public static class EndpointCorsMiddlewareExtensions
{
    public static IServiceCollection AddEndpointCors(this IServiceCollection services)
        => services.AddBindedOptions<EndpointConfiguration>()
            .AddCors();

    public static IApplicationBuilder UseCors(this IApplicationBuilder app, EndpointConfiguration endpointMiddlewareConfiguration)
    {
        var corsConfig = endpointMiddlewareConfiguration.Cors;

        if (corsConfig.IsEnabled)
        {
            app.UseCors(builder =>
            {
                // Configure Origins
                if (corsConfig.AllowAnyOrigin)
                {
                    builder.AllowAnyOrigin();
                }
                else if (corsConfig.AllowedOrigins.Count > 0)
                {
                    builder.WithOrigins(corsConfig.AllowedOrigins.ToArray());
                }

                // Configure Methods
                if (corsConfig.AllowAnyMethod)
                {
                    builder.AllowAnyMethod();
                }
                else if (corsConfig.AllowedMethods.Count > 0)
                {
                    builder.WithMethods(corsConfig.AllowedMethods.ToArray());
                }

                // Configure Headers
                if (corsConfig.AllowAnyHeader)
                {
                    builder.AllowAnyHeader();
                }
                else if (corsConfig.AllowedHeaders.Count > 0)
                {
                    builder.WithHeaders(corsConfig.AllowedHeaders.ToArray());
                }

                // Configure Credentials
                if (corsConfig.AllowCredentials)
                {
                    builder.AllowCredentials();
                }
                else
                {
                    builder.DisallowCredentials();
                }

                // Configure Exposed Headers
                if (corsConfig.ExposedHeaders.Count > 0)
                {
                    builder.WithExposedHeaders(corsConfig.ExposedHeaders.ToArray());
                }

                // Configure Preflight Max Age
                if (corsConfig.PreflightMaxAge.HasValue)
                {
                    builder.SetPreflightMaxAge(TimeSpan.FromSeconds(corsConfig.PreflightMaxAge.Value));
                }
            });
        }

        return app;
    }
}