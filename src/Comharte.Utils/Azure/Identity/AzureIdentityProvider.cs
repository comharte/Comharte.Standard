namespace Comharte.Utils.Azure.Identity;

internal class AzureIdentityProvider : IReadOnlyDictionary<string, IAzureIdentity>, IAzureIdentityProvider
{
    private readonly Dictionary<string, IAzureIdentity> _identities = [];

    private readonly AzureIdentity _defaultIdentity;

    public AzureIdentityProvider(IOptions<AzureIdentityConfiguration> configurationOptions)
    {
        var configuration = configurationOptions.Value;

        _defaultIdentity = new AzureIdentity(configuration.GetDefaultIdentity());
        _identities.Add(AzureIdentityConfiguration.DefaultConfiguration, _defaultIdentity);

        foreach ((var key, var config) in configuration.GetAdditionalIdentities())
        {
            _identities[key] = new AzureIdentity(config, new AzureIdentityOptions() { DefaultIdentity = _defaultIdentity });
        }
    }

    public IAzureIdentity Default => _defaultIdentity;

    public IAzureIdentity this[string key] => _identities[key];

    public IEnumerable<string> Keys => _identities.Keys;

    public IEnumerable<IAzureIdentity> Values => _identities.Values;

    public int Count => _identities.Count;

    public bool ContainsKey(string key) => _identities.ContainsKey(key);

    public bool TryGetValue(string key, [MaybeNullWhen(false)] out IAzureIdentity value) => _identities.TryGetValue(key, out value);

    public IEnumerator<KeyValuePair<string, IAzureIdentity>> GetEnumerator() => _identities.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => _identities.GetEnumerator();
}