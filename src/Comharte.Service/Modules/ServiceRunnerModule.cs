namespace Comharte.Service.Modules;

public interface IServiceRunnerModuleCompatibility
{
    public bool IsCompatibleWith(ServiceMode mode);
}

public interface IServiceRunnerModuleRegistrationOptionsBuilders
{
    public void ConfigureRegistrationOptionsBuilders(IServiceRegistrationOptionsBuilders context, IConfiguration configuration);
}

public interface IServiceRunnerModuleServiceRegistration : IServiceRunnerModuleCompatibility
{
    public void RegisterServices(IServiceCollection services, IConfiguration configuration, ServiceRegistrationContext context);
}

public interface IServiceRunnerModuleHostConfiguration : IServiceRunnerModuleCompatibility
{
    public Task ConfigureHost(IHost host, ServiceRegistrationContext context);
}

public interface IServiceRunnerModule : IServiceRunnerModuleServiceRegistration, IServiceRunnerModuleHostConfiguration, IServiceRunnerModuleRegistrationOptionsBuilders;

public class ServiceRunnerModule : IServiceRunnerModule
{
    public virtual Task ConfigureHost(IHost host, ServiceRegistrationContext context)
        => Task.CompletedTask;

    public virtual void ConfigureRegistrationOptionsBuilders(IServiceRegistrationOptionsBuilders builders, IConfiguration configuration)
    { }

    public virtual bool IsCompatibleWith(ServiceMode mode)
        => true;

    public virtual void RegisterServices(IServiceCollection services, IConfiguration configuration, ServiceRegistrationContext context)
    { }
}