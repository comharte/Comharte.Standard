namespace Comharte.Service.Hosting.Endpoints.Middlewares;

internal static class EndpointMetadataMiddlewareExtensions
{
    public static IServiceCollection AddMetadata(this IServiceCollection services, EndpointConfiguration config)
    {
        if (config.Metadata.IsEnabled)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                var openApiConfig = config.Metadata;

                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = openApiConfig.Title,
                    Version = openApiConfig.Version,
                    Description = openApiConfig.Description,
                    Contact = !string.IsNullOrEmpty(openApiConfig.Contact.Name) ? new OpenApiContact
                    {
                        Name = openApiConfig.Contact.Name,
                        Email = openApiConfig.Contact.Email,
                        Url = !string.IsNullOrEmpty(openApiConfig.Contact.Url) ? new Uri(openApiConfig.Contact.Url) : null
                    } : null,
                    License = !string.IsNullOrEmpty(openApiConfig.License.Name) ? new OpenApiLicense
                    {
                        Name = openApiConfig.License.Name,
                        Url = !string.IsNullOrEmpty(openApiConfig.License.Url) ? new Uri(openApiConfig.License.Url) : null
                    } : null
                });
            });
        }

        return services;
    }

    public static IApplicationBuilder UseMetadata(this IApplicationBuilder app, EndpointConfiguration endpointMiddlewareConfiguration)
    {
        if (endpointMiddlewareConfiguration.Metadata.IsEnabled)
        {
            var openApiConfig = endpointMiddlewareConfiguration.Metadata;

            if (openApiConfig.IsEnabled)
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
        }

        return app;
    }
}