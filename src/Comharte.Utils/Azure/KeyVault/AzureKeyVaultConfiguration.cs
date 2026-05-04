using static Comharte.Utils.Azure.KeyVault.AzureKeyVaultConfiguration;

namespace Comharte.Utils.Azure.KeyVault;

public class AzureKeyVaultConfiguration : Dictionary<string, KeyVaultModel>
{
    public static Dictionary<string, Func<AzureKeyVaultConfiguration, bool>> GetValidators()
        => new()
        {
            { "EMPTY_VAULT_KEY", config => config.Keys.All(key => !string.IsNullOrEmpty(key)) },
            { "EMPTY_VAULT_URI", config => config.Values.All(value => !string.IsNullOrEmpty(value.VaultUri)) }
        };

    public class KeyVaultModel
    {
        public string VaultUri { get; set; } = string.Empty;

        public List<string> Prefixes { get; set; } = [];
    }
}