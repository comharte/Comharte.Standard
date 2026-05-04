namespace Comharte.Core.Cache.InMemory.FactoryCache;

public static class FactoryCacheRegistrationExtensions
{
    public static IServiceCollection AddFactoryCache<TComponent, TComponentKey, TBuilder>(
        this IServiceCollection services, bool useRegisteredBuilder = false)
        where TComponentKey : notnull
        where TBuilder : class, IFactoryCacheComponentBuilder<TComponent, TComponentKey>
    {
        if (!services.IsRegistered<FactoryCacheOptions>())
        {
            services.AddSingleton(provider =>

                new FactoryCacheOptions()
                {
                    CleanUpTaskInterval = TimeSpan.FromMinutes(3),
                    CancellationToken = provider.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping
                }
            );
        }

        services.AddSingleton<IFactoryCache<TComponent, TComponentKey>, FactoryCache<TComponent, TComponentKey>>();

        if (useRegisteredBuilder)
        {
            services.AddSingleton<IFactoryCacheComponentBuilder<TComponent, TComponentKey>>(sp => sp.GetRequiredService<TBuilder>());
        }
        else
        {
            services.AddSingleton<IFactoryCacheComponentBuilder<TComponent, TComponentKey>, TBuilder>();
        }

        return services;
    }
}