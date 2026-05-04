namespace Comharte.Service.Hosting.Endpoints;

public static class EndpointRegistration
{
    public class Options
    {
        private readonly EndpointsCollection _endpoints;

        private readonly AuthorizationPolicyCollection _authorizationPolicies;

        public Options(Action<Options>? builder)
        {
            _endpoints = new EndpointsCollection();
            _authorizationPolicies = new AuthorizationPolicyCollection();
            builder?.Invoke(this);
        }

        public EndpointsCollection Endpoints => _endpoints;

        public AuthorizationPolicyCollection AuthorizationPolicies => _authorizationPolicies;
    }

    public static IApplicationBuilder UseServiceEndpoints(this IApplicationBuilder app, Options options)
    {
        app.UseEndpoints(endpointsBuilder =>
        {
            foreach (var endpoint in options.Endpoints.GetAll())
            {
                endpoint.AddEndpoint(endpointsBuilder);
            }
        });

        return app;
    }

    internal static Action<Options> CreateEndpointsOptionsBuilder(this IConfiguration configuration)
    {
        var endpointConfiguration = configuration.GetSectionValueOrDefault(EndpointConfiguration.DEFAULT);

        return options =>
        {
            options.Endpoints.AddEndpointConditionaly(new PingEndpoint(), endpointConfiguration.SystemEndpoints.PingEnabled);
            options.Endpoints.AddEndpointConditionaly(new HealthCheckEndpoint(), endpointConfiguration.SystemEndpoints.HealthCheckEnabled);
            options.Endpoints.AddEndpointConditionaly(new HelloWorldEndpoint(), endpointConfiguration.SystemEndpoints.HelloWorldEnabled);
        };
    }

    internal static IServiceCollection AddEndpoints(this IServiceCollection services, IConfiguration configuration, Action<Options>? optionsBuilder)
    {
        var endpointConfiguration = configuration.GetSectionValueOrDefault(EndpointConfiguration.DEFAULT);

        var options = new Options(optionsBuilder);

        services.AddScoped<EndpointExecutionServices>()
            .AddSingleton(endpointConfiguration)
            .AddAuthentication(endpointConfiguration)
            .AddAuthorization(endpointConfiguration, options);

        return services;
    }

    private static IServiceCollection AddAuthentication(this IServiceCollection services, EndpointConfiguration configuration)
    {
        if (configuration.Authentication.Bearer.Count == 0)
        {
            throw new ConfigurationException("At least one bearer authentication scheme must be configured for the endpoints to function properly.");
        }

        services.AddAuthentication()
            .AddAuthenticationJwtBearer(configuration.Authentication);

        return services;
    }

    private static AuthenticationBuilder AddAuthenticationJwtBearer(this AuthenticationBuilder builder, EndpointConfiguration.AuthenticationConfiguration configuration)
    {
        foreach (var authentication in configuration.Bearer)
        {
            builder.AddJwtBearer(authentication.Key, options =>
            {
                options.Authority = authentication.Value.Authority;
                options.Audience = authentication.Value.Audience;
            });
        }

        return builder;
    }

    private static IServiceCollection AddAuthorization(this IServiceCollection services, EndpointConfiguration configuration, Options options)
    {
        var authenticationSchemes = configuration.Authentication.Bearer.Keys;

        services.AddAuthorization(configure =>
        {
            configure
            .AddDefaultPolicy(authenticationSchemes)
            .AddFallbackPolicy(authenticationSchemes)
            .AddAnonymousPolicy(authenticationSchemes)
            .AddBasicAuthenticationPolicy(authenticationSchemes)
            .AddBasicRoleAuthorizationPolicy(authenticationSchemes)
            .AddPolicy(authenticationSchemes, options.AuthorizationPolicies.PoliciesWithContext)
            .AddPolicy(authenticationSchemes, options.AuthorizationPolicies.PoliciesWithBuilder);
        });

        return services;
    }
}