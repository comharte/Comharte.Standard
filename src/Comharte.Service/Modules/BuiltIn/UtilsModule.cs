namespace Comharte.Service.Modules.BuiltIn;

internal class UtilsModule : ServiceRunnerModule
{
    public override async Task ConfigureHost(IHost host, ServiceRegistrationContext context)
    {
        await host.UseRepository();
        await host.RunAzureServiceBus();
    }

    public override void RegisterServices(IServiceCollection services, IConfiguration configuration, ServiceRegistrationContext context)
    {
        services.AddHealthChecks();

        services.AddCaching()
            .AddRepository(configuration, context.GetOptionsBuilder<RepositoryRegistration.Options>())
            .AddIdentityProvider()
            .AddExecutionContext()
            .AddAzureIdentity()
            .AddAsyncTransit(context.GetOptionsBuilder<AsyncTransitRegistration.Options>())
            .AddAzureServiceBus();
    }
}