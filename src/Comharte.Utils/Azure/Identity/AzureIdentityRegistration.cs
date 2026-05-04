namespace Comharte.Utils.Azure.Identity;

public static class AzureIdentityRegistration
{
    public static IAzureIdentityProvider CreateAzureIdentityProvider(this IConfiguration configurationSource)
    {
        var configuration = configurationSource.Create(AzureIdentityConfiguration.GetValidators());
        return new AzureIdentityProvider(Options.Create(configuration));
    }

    public static IServiceCollection AddAzureIdentity(this IServiceCollection services)
    {
        services.ThrowIfRegistered<IAzureIdentityProvider>();

        var azureIdentityConfiguration = services.AddBindedValidatedOptions(AzureIdentityConfiguration.GetValidators());

        services.AddSingleton<AzureIdentityProvider>();
        services.AddSingleton<IAzureIdentityProvider>(provider => provider.GetRequiredService<AzureIdentityProvider>());
        services.AddSingleton<IAzureIdentity>(services => services.GetRequiredService<AzureIdentityProvider>().Default);

        return services;
    }
}