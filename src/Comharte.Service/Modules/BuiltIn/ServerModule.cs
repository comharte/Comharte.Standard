namespace Comharte.Service.Modules.BuiltIn;

internal class ServerModule : IServiceRunnerModule
{
    public ServerModule()
    { }

    public bool IsCompatibleWith(ServiceMode mode)
        => mode.ServerEnabled;

    public async Task ConfigureHost(IHost host, ServiceRegistrationContext context)
    {
        if (host is not WebApplication webApp)
        {
            throw new InternalServiceCriticalException("Server module requires web application to run.");
        }

        var endpointConfiguration = webApp.Services.GetRequiredService<EndpointConfiguration>();
        var endpointRegistrationOptions = new EndpointRegistration.Options(context.GetOptionsBuilder<EndpointRegistration.Options>());

        webApp.UseExecutionGateway()
            .UseRouting()
            .UseCors(endpointConfiguration)
            .UseAuthentication()
            .UseAuthorization()
            .UseServiceEndpoints(endpointRegistrationOptions);
    }

    public void RegisterServices(IServiceCollection services, IConfiguration configuration, ServiceRegistrationContext context)
    {
        services.AddEndpoints(configuration, context.GetOptionsBuilder<EndpointRegistration.Options>());
    }

    public void ConfigureRegistrationOptionsBuilders(IServiceRegistrationOptionsBuilders builders, IConfiguration configuration)
    {
        builders.AddOptionsBuilder(configuration.CreateEndpointsOptionsBuilder());
    }
}