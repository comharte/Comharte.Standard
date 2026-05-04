namespace Comharte.Tests.Unit.Comharte.Utils.Azure.Identity;

public class AzureIdentityRegistrationTests
{
    private static IServiceProvider BuildServiceProvider(Dictionary<string, string?> configEntries)
    {
        var configurationBuilder = new ConfigurationBuilder();
        configurationBuilder.AddInMemoryCollection(configEntries);
        var configuration = configurationBuilder.Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddAzureIdentity();

        return services.BuildServiceProvider();
    }

    private static IConfiguration BuildConfiguration(Dictionary<string, string?> configEntries)
    {
        var configurationBuilder = new ConfigurationBuilder();
        configurationBuilder.AddInMemoryCollection(configEntries);
        return configurationBuilder.Build();
    }

    [Fact]
    public void AddAzure_RegistersAzureIdentityProviderAndDefaultIdentity()
    {
        // Arrange
        var configEntries = new Dictionary<string, string?>
        {
            { "AzureIdentityConfiguration:Default:AuthType", "Default" },
            { "AzureIdentityConfiguration:Default:TenantId", "tenant" },
            { "AzureIdentityConfiguration:Default:ClientId", "client" }
        };

        var provider = BuildServiceProvider(configEntries);

        // Act
        var azureIdentityProvider = provider.GetService<IAzureIdentityProvider>();
        var azureIdentityProviderConcrete = provider.GetService<AzureIdentityProvider>();

        // Assert
        Assert.NotNull(azureIdentityProvider);
        Assert.NotNull(azureIdentityProviderConcrete);
        Assert.Same(azureIdentityProviderConcrete, azureIdentityProvider);
    }

    [Fact]
    public void AddAzure_Throws_WhenAlreadyRegistered()
    {
        // Arrange
        var configEntries = new Dictionary<string, string?>
        {
            { "AzureIdentityConfiguration:Default:AuthType", "Default" },
            { "AzureIdentityConfiguration:Default:TenantId", "tenant" },
            { "AzureIdentityConfiguration:Default:ClientId", "client" }
        };

        var configurationBuilder = new ConfigurationBuilder();
        configurationBuilder.AddInMemoryCollection(configEntries);
        var configuration = configurationBuilder.Build();

        var services = new ServiceCollection();
        // Simulate already registered IAzureIdentityProvider
        services.AddSingleton(new Mock<IAzureIdentityProvider>().Object);

        // Act & Assert
        Assert.Throws<ConfigurationException>(() => services.AddAzureIdentity());
    }

    [Fact]
    public void CreateAzureIdentity_ReturnsProvider_WhenConfigurationIsValid()
    {
        // Arrange
        var configEntries = new Dictionary<string, string?>
        {
            { "AzureIdentityConfiguration:Default:AuthType", "Default" },
            { "AzureIdentityConfiguration:Default:TenantId", "tenant" },
            { "AzureIdentityConfiguration:Default:ClientId", "client" }
        };
        var configuration = BuildConfiguration(configEntries);

        // Act
        var provider = configuration.CreateAzureIdentityProvider();

        // Assert
        Assert.NotNull(provider);
        Assert.True(provider.ContainsKey(AzureIdentityConfiguration.DefaultConfiguration));
        Assert.NotNull(provider.Default);
    }

    [Fact]
    public void CreateAzureIdentity_ThrowsConfigurationException_WhenSectionMissing()
    {
        // Arrange
        var configEntries = new Dictionary<string, string?>(); // No AzureIdentityConfiguration section
        var configuration = BuildConfiguration(configEntries);

        // Act & Assert
        Assert.Throws<ConfigurationException>(() => configuration.CreateAzureIdentityProvider());
    }

    [Fact]
    public void CreateAzureIdentity_ThrowsConfigurationException_WhenValidationFails()
    {
        // Arrange
        var configEntries = new Dictionary<string, string?>
        {
            // Missing AuthType
            { "AzureIdentityConfiguration:Default:TenantId", "tenant" },
            { "AzureIdentityConfiguration:Default:ClientId", "client" }
        };
        var configuration = BuildConfiguration(configEntries);

        // Act & Assert
        Assert.Throws<ConfigurationException>(() => configuration.CreateAzureIdentityProvider());
    }
}