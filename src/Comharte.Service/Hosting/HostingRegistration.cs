namespace Comharte.Service.Hosting;

internal static class HostingRegistration
{
    public static IServiceCollection AddHosting(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IAsyncTransitReceiver, AsyncTransitReceiver>();

        return services;
    }
}