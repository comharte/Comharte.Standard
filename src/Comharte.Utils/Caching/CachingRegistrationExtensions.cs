namespace Comharte.Utils.Caching;

public static class CachingRegistrationExtensions
{
    public static IServiceCollection AddCaching(this IServiceCollection services)
    {
        services.AddDistributedMemoryCache();

        return services;
    }
}