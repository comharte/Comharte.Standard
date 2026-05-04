namespace Comharte.Utils.Azure.ServiceBus;

public static class AzureServiceBusRegistration
{
    public static IServiceCollection AddAzureServiceBus(this IServiceCollection services)
        => services
        //Validation
        .ThrowIfRegistered<AzureServiceBusInitializer>()
        .ThrowIfDependencyNotRegistered<IAzureIdentity>()
        .ThrowIfDependencyNotRegistered<IAzureServiceBusProcessorMessageHandler>()
        //Configuration
        .AddBindedValidatedOptions(AzureServiceBusConfiguration.GetValidators())
        //Initializer
        .AddSingleton<AzureServiceBusInitializer>()
        .AddSingleton<IInitializableComponent>(sp => sp.GetRequiredService<AzureServiceBusInitializer>())
        //Client
        .AddFactoryCache<AzureServiceBusClient, string, AzureServiceBusClientFactory>()
        //Processor
        .AddSingleton<AzureServiceBusProcessorFactory>()
        .AddFactoryCache<AzureServiceBusProcessor, string, AzureServiceBusProcessorFactory>(useRegisteredBuilder: true)
        .AddSingleton<AzureServiceBusProcessorErrorHandler>()
        .AddSingleton<IAzureServiceBusProcessorErrorHandler>(sp => sp.GetRequiredService<AzureServiceBusProcessorErrorHandler>())
        //Senders
        .AddSingleton<AzureServiceBusSenderFactory>()
        .AddSingleton<IAzureServiceBusSenderFactory>(sp => sp.GetRequiredService<AzureServiceBusSenderFactory>())
        .AddFactoryCache<AzureServiceBusSender, string, AzureServiceBusSenderFactory>(useRegisteredBuilder: true);

    public static async Task RunAzureServiceBus(this IHost host)
    {
        var initializer = host.Services.GetRequiredService<AzureServiceBusInitializer>();
        var hostLifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
        await initializer.Initialize(hostLifetime.ApplicationStopping);
    }
}