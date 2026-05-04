using static Comharte.Utils.Azure.Identity.AzureIdentityConfiguration;

namespace Comharte.Utils.Azure.Identity;

internal class AzureIdentityConfiguration : Dictionary<string, IdentityModel>
{
    public const string DefaultConfiguration = "Default";

    public static Dictionary<string, Func<AzureIdentityConfiguration, bool>> GetValidators()
        => new()
        {
            { "EMPTY_IDENTITY_COLLECTION", config => config.Count > 0 },
            { "INVALID_AUTH_TYPE", config => config.All(c => !string.IsNullOrEmpty(c.Value.AuthType)) },
            { "MISSING_DEFAULT_CONFIGURATION", conifg => conifg.ContainsKey(DefaultConfiguration) }
        };

    public class IdentityModel
    {
        public string AuthType { get; set; } = string.Empty;

        public string TenantId { get; set; } = string.Empty;

        public string? ClientId { get; set; } = string.Empty;

        public string ClientSecret { get; set; } = string.Empty;

        public string ClientCertificatePath { get; set; } = string.Empty;
    }

    public void Validate()
    {
        var failures = new List<string>();
        
        foreach (var validator in GetValidators())
        {
            if (!validator.Value(this))
            {
                failures.Add(validator.Key);
            }
        }

        if (failures.Count > 0)
        {
            throw new ConfigurationException($"Azure Identity Configuration is invalid. Failures: {string.Join(", ", failures)}");
        }
    }

    public IdentityModel GetDefaultIdentity()
        => this[DefaultConfiguration];

    public IEnumerable<KeyValuePair<string, IdentityModel>> GetAdditionalIdentities()
        => this.Where(kv => !kv.Key.Equals(DefaultConfiguration));
}