namespace Comharte.Utils.Azure.KeyVault;

public static class AzureKeyVaultRegistration
{
    public static IHostApplicationBuilder AddAzureKeyVaultConfiguration(this IHostApplicationBuilder hostBuilder)
    {
        var credentials = hostBuilder.Configuration
            .CreateAzureIdentityProvider()
            .Default
            .Credentials;

        var configuration = hostBuilder.Configuration.Create(AzureKeyVaultConfiguration.GetValidators());

        foreach (var configurationSource in configuration.Values)
        {
            hostBuilder.Configuration.AddAzureKeyVault(
                new Uri(configurationSource.VaultUri)
                , credentials
                , new AzureKeyVaultSecretManager(configurationSource.Prefixes));
        }

        return hostBuilder;
    }
}