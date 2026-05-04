namespace Comharte.Utils.Azure.Identity;

internal class AzureIdentity : IAzureIdentity
{
    private static bool ThrowIfPropertyIsEmpty(AzureIdentityConfiguration.IdentityModel configuration, string? propertyValue, string propertyName)
        => string.IsNullOrWhiteSpace(propertyValue)
            ? throw new ConfigurationException($"{propertyName} cannot be null or empty when using {configuration.AuthType} authentication.")
            : false;

    private static TokenCredential CreateDefaultIdentity(AzureIdentityConfiguration.IdentityModel configuration, AzureIdentityOptions options)
    {
        return new DefaultAzureCredential();
    }

    private static TokenCredential CreateWorkloadIdentity(AzureIdentityConfiguration.IdentityModel configuration, AzureIdentityOptions options)
    {
        ThrowIfPropertyIsEmpty(configuration, configuration.TenantId, nameof(configuration.TenantId));
        ThrowIfPropertyIsEmpty(configuration, configuration.ClientId, nameof(configuration.ClientId));

        return new WorkloadIdentityCredential(new WorkloadIdentityCredentialOptions
        {
            TenantId = configuration.TenantId,
            ClientId = configuration.ClientId,
        });
    }

    private static TokenCredential CreateClientCertificate(AzureIdentityConfiguration.IdentityModel configuration, AzureIdentityOptions options)
    {
        ThrowIfPropertyIsEmpty(configuration, configuration.TenantId, nameof(configuration.TenantId));
        ThrowIfPropertyIsEmpty(configuration, configuration.ClientId, nameof(configuration.ClientId));
        ThrowIfPropertyIsEmpty(configuration, configuration.ClientCertificatePath, nameof(configuration.ClientCertificatePath));

        var certificateSource = new AzureIdentityCertificateSource(configuration.ClientCertificatePath);

        var credentials = options.DefaultIdentity?.Credentials ?? CreateDefaultIdentity(configuration, options);

        var certificate = certificateSource.GetCertificate(credentials);

        return new ClientCertificateCredential(configuration.TenantId, configuration.ClientId, certificate, new ClientCertificateCredentialOptions());
    }

    private static TokenCredential CreateManagedIdentity(AzureIdentityConfiguration.IdentityModel configuration, AzureIdentityOptions options)
    {
        var managedIdentityId = string.IsNullOrWhiteSpace(configuration.ClientId)
            ? ManagedIdentityId.SystemAssigned
            : ManagedIdentityId.FromUserAssignedClientId(configuration.ClientId);

        return new ManagedIdentityCredential(managedIdentityId);
    }

    private static KeyValuePair<string, Func<AzureIdentityConfiguration.IdentityModel, AzureIdentityOptions, TokenCredential>> CreateFactoryEntry(Func<AzureIdentityConfiguration.IdentityModel, AzureIdentityOptions, TokenCredential> factory)
        => new(factory.Method.Name.Replace("Create", "").Replace("Identity", ""), factory);

    private static readonly Dictionary<string, Func<AzureIdentityConfiguration.IdentityModel, AzureIdentityOptions, TokenCredential>> _factories = new([
             CreateFactoryEntry(CreateDefaultIdentity)
            ,CreateFactoryEntry(CreateWorkloadIdentity)
            ,CreateFactoryEntry(CreateManagedIdentity)
            ,CreateFactoryEntry(CreateClientCertificate)
        ]);

    private readonly TokenCredential _credentials;

    private readonly string? _clientId;

    internal AzureIdentity(AzureIdentityConfiguration.IdentityModel configuration, AzureIdentityOptions? options = null)
    {
        if (!_factories.TryGetValue(configuration.AuthType, out var factory))
        {
            throw new ConfigurationException($"Unsupported AuthType '{configuration.AuthType}' specified in AzureIdentity configuration.");
        }
        _credentials = factory(configuration, options ?? new AzureIdentityOptions());
        _clientId = configuration.ClientId;
    }

    public TokenCredential Credentials => _credentials;

    public async Task<string> GetTokenAsync(string scope, string? parentRequestId, CancellationToken cancellationToken)
    {
        var token = await _credentials.GetTokenAsync(new TokenRequestContext([scope], parentRequestId), cancellationToken);
        return token.Token;
    }

    public async Task<string> GetTokenAsync(string scope, CancellationToken cancellationToken)
        => await GetTokenAsync(scope, null, cancellationToken);

    public async Task<string> GetSelfTokenAsync(CancellationToken cancellationToken)
        => string.IsNullOrWhiteSpace(_clientId)
            ? throw new InternalServiceCriticalException("ClientId must be specified in the configuration to get a self token.")
            : await GetTokenAsync($"{_clientId}/.default", cancellationToken);
}