namespace Comharte.Utils.Azure.Identity;

internal class AzureIdentityCertificateSource
{
    private static X509Certificate2 GetFromFile(IEnumerable<string> parameters, TokenCredential? defaultCredentials)
    {
        if (parameters.Count() != 1)
        {
            throw new ConfigurationException("File certificate provider requires 1 parameters: <FilePath>");
        }

        return X509CertificateLoader.LoadCertificateFromFile(parameters.ElementAt(0));
    }

    private static X509Certificate2 GetFromKeyVault(IEnumerable<string> parameters, TokenCredential? defaultCredentials)
    {
        if (parameters.Count() != 2)
        {
            throw new ConfigurationException("KeyVault certificate provider requires 2 parameters: <KeyVaultUrl>|<CertificateName>");
        }

        if (defaultCredentials == null)
        {
            throw new ConfigurationException("KeyVault certificate provider requires a default identity to be configured in AzureIdentityOptions.");
        }

        var keyVaultUrl = parameters.ElementAt(0);
        var keyVaultCertificateName = parameters.ElementAt(1);

        var keyVaultClient = new CertificateClient(new Uri(keyVaultUrl), defaultCredentials);

        return keyVaultClient
            .DownloadCertificate(keyVaultCertificateName)
            .Value;
    }

    private static X509Certificate2 GetFromStore(IEnumerable<string> parameters, TokenCredential? defaultCredentials)
    {
        if (parameters.Count() != 2)
        {
            throw new ConfigurationException("Store certificate provider requires 2 parameters: <StoreLocation>|<SubjectName>");
        }

        var storeLocation = parameters.ElementAt(0);

        if (!Enum.TryParse<StoreLocation>(storeLocation, true, out var location))
        {
            throw new ConfigurationException($"Store location '{storeLocation}' is not valid.");
        }

        var store = new X509Store(location);

        store.Open(OpenFlags.ReadOnly);

        return store.Certificates.Find(X509FindType.FindBySubjectName, parameters.ElementAt(1), false).Single();
    }

    private static KeyValuePair<string, Func<IEnumerable<string>, TokenCredential?, X509Certificate2>> CreateProviderEntry(Func<IEnumerable<string>, TokenCredential?, X509Certificate2> provider)
        => new(provider.Method.Name.Replace("GetFrom", ""), provider);

    private static readonly Dictionary<string, Func<IEnumerable<string>, TokenCredential?, X509Certificate2>> _providers = new([
        CreateProviderEntry(GetFromFile),
        CreateProviderEntry(GetFromKeyVault),
        CreateProviderEntry(GetFromStore)
    ]);

    private readonly string[] _parameters;

    public AzureIdentityCertificateSource(string certificatePath)
    {
        _parameters = certificatePath.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (_parameters.Length == 0)
        {
            throw new ConfigurationException("Certificate path is not valid.");
        }
    }

    public X509Certificate2 GetCertificate(TokenCredential? defaultCredentials)
    {
        if (!_providers.TryGetValue(_parameters[0], out var provider))
        {
            throw new ConfigurationException($"Certificate provider '{_parameters[0]}' is not supported.");
        }

        return provider(_parameters.Skip(1), defaultCredentials);
    }
}