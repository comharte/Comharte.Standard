namespace Comharte.Service.Modules.BuiltIn;

internal class ServiceModule : ServiceRunnerModule
{
    public override void RegisterServices(IServiceCollection services, IConfiguration configuration, ServiceRegistrationContext context)
    {
        services.AddApplication(configuration, context.GetOptionsBuilder<ApplicationRegistration.Options>())
            .AddHosting(configuration);
    }
}