namespace Comharte.Tests.Unit.Comharte.Utils.Azure.Identity;

public class AzureIdentityProviderTests
{
    private AzureIdentityConfiguration CreateConfigWithDefaultAndAdditional()
    {
        var config = new AzureIdentityConfiguration
        {
            [AzureIdentityConfiguration.DefaultConfiguration] = new AzureIdentityConfiguration.IdentityModel
            {
                AuthType = "Default",
                TenantId = "defaultTenant",
                ClientId = "defaultClient"
            },
            ["Additional"] = new AzureIdentityConfiguration.IdentityModel
            {
                AuthType = "Workload",
                TenantId = "additionalTenant",
                ClientId = "additionalClient"
            }
        };
        return config;
    }

    [Fact]
    public void Constructor_InitializesDefaultAndAdditionalIdentities()
    {
        // Arrange
        var config = CreateConfigWithDefaultAndAdditional();
        var options = Options.Create(config);

        // Act
        var provider = new AzureIdentityProvider(options);

        // Assert
        Assert.NotNull(provider.Default);
        Assert.Equal(2, provider.Count);
        Assert.True(provider.ContainsKey(AzureIdentityConfiguration.DefaultConfiguration));
        Assert.True(provider.ContainsKey("Additional"));
        Assert.NotNull(provider[AzureIdentityConfiguration.DefaultConfiguration]);
        Assert.NotNull(provider["Additional"]);
    }

    [Fact]
    public void Indexer_ReturnsCorrectIdentity()
    {
        // Arrange
        var config = CreateConfigWithDefaultAndAdditional();
        var options = Options.Create(config);
        var provider = new AzureIdentityProvider(options);

        // Act
        var defaultIdentity = provider[AzureIdentityConfiguration.DefaultConfiguration];
        var additionalIdentity = provider["Additional"];

        // Assert
        Assert.NotNull(defaultIdentity);
        Assert.NotNull(additionalIdentity);
        Assert.NotSame(defaultIdentity, additionalIdentity);
    }

    [Fact]
    public void TryGetValue_ReturnsTrueAndIdentity_WhenKeyExists()
    {
        // Arrange
        var config = CreateConfigWithDefaultAndAdditional();
        var options = Options.Create(config);
        var provider = new AzureIdentityProvider(options);

        // Act
        var found = provider.TryGetValue("Additional", out var identity);

        // Assert
        Assert.True(found);
        Assert.NotNull(identity);
    }

    [Fact]
    public void TryGetValue_ReturnsFalse_WhenKeyDoesNotExist()
    {
        // Arrange
        var config = CreateConfigWithDefaultAndAdditional();
        var options = Options.Create(config);
        var provider = new AzureIdentityProvider(options);

        // Act
        var found = provider.TryGetValue("MissingKey", out var identity);

        // Assert
        Assert.False(found);
        Assert.Null(identity);
    }

    [Fact]
    public void Keys_And_Values_ExposeIdentities()
    {
        // Arrange
        var config = CreateConfigWithDefaultAndAdditional();
        var options = Options.Create(config);
        var provider = new AzureIdentityProvider(options);

        // Act & Assert
        Assert.Contains(AzureIdentityConfiguration.DefaultConfiguration, provider.Keys);
        Assert.Contains("Additional", provider.Keys);
        Assert.Equal(2, provider.Values.Count());
    }
}