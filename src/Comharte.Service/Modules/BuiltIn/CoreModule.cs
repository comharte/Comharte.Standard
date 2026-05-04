namespace Comharte.Service.Modules.BuiltIn;

internal class CoreModule : ServiceRunnerModule
{
    public override void RegisterServices(IServiceCollection services, IConfiguration configuration, ServiceRegistrationContext context)
    {
        services.AddTime(context.GetOptionsBuilder<TimeRegistration.Options>())
            .AddThreading();
    }
}