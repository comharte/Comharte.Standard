namespace Comharte.Utils.AsyncTransit;

public static class AsyncTransitRegistration
{
    public class Options
    {
        private readonly HashSet<Assembly> transitRouteAssemblies = [];

        public Options(Action<Options>? builder)
        {
            builder?.Invoke(this);
        }

        internal IReadOnlyCollection<Assembly> TransitRouteAssemblies => transitRouteAssemblies;

        public void AddTransitRouteFromAssembly(Assembly assembly)
            => transitRouteAssemblies.Add(assembly);

        public void AddTransitRouteFromAssembly<TAnyAssemblyType>()
            => AddTransitRouteFromAssembly(typeof(TAnyAssemblyType).Assembly);
    }

    public static IServiceCollection AddAsyncTransit(this IServiceCollection services, Action<Options>? configure)
        => services.AddAsyncTransit(new Options(configure));

    private static IServiceCollection AddAsyncTransit(this IServiceCollection services, Options options)
        => services
        //Validation
        .ThrowIfRegistered<IAsyncTransitDispatcher>()
        .ThrowIfDependencyNotRegistered<IAsyncTransitReceiver>()
        //Adapters
        .AddSingleton<IAzureServiceBusProcessorMessageHandler, AzureServiceBusProcessorAdapter>()
        .AddSingleton<IAsyncTransitDispatcherAdapter, AzureServiceBusSenderAdapter>()
        //Dispatcher
        .AddSingleton<IAsyncTransitDispatcher, AsyncTransitDispatcher>()
        //Routes with auto-registration
        .AddSingleton<AsyncTransitRouteMapping>()
        .AddServices<IAsyncTransitRouteMappingBuilder>(options.TransitRouteAssemblies.GetTypesWithInterfaceImplementation<IAsyncTransitRouteMappingBuilder>(), ServiceLifetime.Singleton);
}