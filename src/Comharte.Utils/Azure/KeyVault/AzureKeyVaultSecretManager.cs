namespace Comharte.Utils.Azure.KeyVault;

internal class AzureKeyVaultSecretManager : KeyVaultSecretManager
{
    private const string KeyVaultConfigurationPathKeyDelimiter = "--";

    private readonly List<string> _prefixes = [];

    public AzureKeyVaultSecretManager(List<string> prefixes)
    {
        foreach (var prefix in prefixes)
        {
            _prefixes.Add(prefix.EndsWith(KeyVaultConfigurationPathKeyDelimiter) ? prefix : $"{prefix}{KeyVaultConfigurationPathKeyDelimiter}");
        }
    }

    public AzureKeyVaultSecretManager(string prefix)
        : this([prefix])
    { }

    public override string GetKey(KeyVaultSecret secret)
    {
        var qualifiedPrefixes = _prefixes.Where(prf => secret.Name.StartsWith(prf, StringComparison.OrdinalIgnoreCase));

        if (!qualifiedPrefixes.Any())
        {
            return secret.Name;
        }

        if (qualifiedPrefixes.Count() > 1)
        {
            throw new InternalServiceCriticalException($"Secret '{secret.Name}' matches multiple prefixes: {string.Join(", ", qualifiedPrefixes)}");
        }

        return secret.Name[qualifiedPrefixes.Single().Length..].Replace("--", ConfigurationPath.KeyDelimiter);
    }
}