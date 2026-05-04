using static Comharte.Utils.HttpClients.HttpClientsConfiguration;

namespace Comharte.Utils.HttpClients;

internal static class HttpClientsRegistration
{
    private sealed class HttpClientsRegistrationMarkup;

    public class HttpClientsOptions
    {
        public HttpClientsOptions(HttpClientsDelegatingHandlerRegistration handlers, Action<HttpClientsOptions>? builder = null)
        {
            DelegatingHandlerRegistration = handlers;
            builder?.Invoke(this);
        }

        internal HttpClientsDelegatingHandlerRegistration DelegatingHandlerRegistration { get; private set; }

        public void AddDelegatingHandler<THandler>(string? dedicatedClient = null)
            where THandler : DelegatingHandler
            => DelegatingHandlerRegistration.AddDelegatingHandler<THandler>(dedicatedClient);

        public void AddDelegatingHandler<THandler>(Func<THandler> handlerFactory, string? dedicatedClient = null)
            where THandler : DelegatingHandler
            => DelegatingHandlerRegistration.AddDelegatingHandler(handlerFactory, dedicatedClient);
    }

    public static IServiceCollection AddHttpClients(this IServiceCollection services, IConfiguration appConfiguration, Action<HttpClientsOptions>? builder = null)
    {
        services.EnsureSingleRegistration<HttpClientsRegistrationMarkup>();

        var options = new HttpClientsOptions(new HttpClientsDelegatingHandlerRegistration(services), builder);

        var configurations = appConfiguration.GetSectionValueOrDefault(HttpClientsConfiguration.DEFAULT);

        services.AddSingleton(configurations);

        foreach (var (clientKey, clientOptions) in configurations)
        {
            services.ConfigureClient(clientKey, clientOptions)
                .ConfigurePrimaryClientHandler(clientOptions)
                .ConfigureResilience(clientOptions)
                .ConfigureDelegatingHandlers(clientKey, options.DelegatingHandlerRegistration);
        }

        return services;
    }

    private static IHttpClientBuilder ConfigureClient(this IServiceCollection services, string key, HttpClientConfiguration options)
    {
        return services.AddHttpClient(key, configuration =>
        {
            configuration.BaseAddress = new Uri(options.BaseAddress);

            if (options.Timeout.HasValue)
            {
                configuration.Timeout = TimeSpan.FromMilliseconds(options.Timeout.Value);
            }
        });
    }

    private static IHttpClientBuilder ConfigurePrimaryClientHandler(this IHttpClientBuilder builder, HttpClientConfiguration configuration)
    {
        builder.ConfigurePrimaryHttpMessageHandler(() =>
        {
            var httpClientHandler = new HttpClientHandler();

            if (configuration.ByPassServerCertificatValidation.HasValue && configuration.ByPassServerCertificatValidation.Value)
            {
                httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => { return true; };
            }

            return httpClientHandler;
        });

        return builder;
    }

    private static IHttpClientBuilder ConfigureResilience(this IHttpClientBuilder builder, HttpClientConfiguration configuration)
    {
        if (configuration.CustomResilience == null)
        {
            builder.AddStandardResilienceHandler();
        }
        else
        {
            builder.AddResilienceHandler("default", configure =>
            {
                configure.AddTimeout(TimeSpan.FromMilliseconds(configuration.CustomResilience.Timeout));
                configure.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = configuration.CustomResilience.MaxRetryAttempts,
                    BackoffType = DelayBackoffType.Exponential,
                    Delay = TimeSpan.FromMilliseconds(configuration.CustomResilience.RetryDelay),
                    UseJitter = configuration.CustomResilience.UseJitter,
                });

                if (configuration.CustomResilience.CircuitBreaker)
                {
                    configure.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions());
                }
            });
        }

        return builder;
    }

    private static IHttpClientBuilder ConfigureDelegatingHandlers(this IHttpClientBuilder builder, string clientKey, HttpClientsDelegatingHandlerRegistration delegatingHandlerRegistration)
    {
        foreach (var handler in delegatingHandlerRegistration.GetDedicatedClientBuilders(clientKey))
        {
            handler(builder);
        }

        foreach (var handler in delegatingHandlerRegistration.GetGlobalClientBuilders())
        {
            handler(builder);
        }

        return builder;
    }
}