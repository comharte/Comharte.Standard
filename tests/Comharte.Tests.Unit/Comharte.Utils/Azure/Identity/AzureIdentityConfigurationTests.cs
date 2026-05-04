namespace Comharte.Tests.Unit.Comharte.Utils.Azure.Identity;

public class AzureIdentityConfigurationTests
{
    private static IServiceProvider BuildServiceProvider(Dictionary<string, string?> configurationEntries)
    {
        var configurationBuilder = new ConfigurationBuilder();
        configurationBuilder.AddInMemoryCollection(configurationEntries);
        var configuration = configurationBuilder.Build();

        var services = new ServiceCollection();
        services.AddAzureIdentity();
        services.AddSingleton<IConfiguration>(configuration);

        return services.BuildServiceProvider();
    }

    [Fact]
    public void IOptions_AzureIdentityConfiguration_ShouldReturnValidatedConfiguration()
    {
        // Arrange
        var authKey = "Default";
        var authTypeValue = "Default";

        var serviceProvider = BuildServiceProvider(new Dictionary<string, string?>
        {
            { $"{nameof(AzureIdentityConfiguration)}:{authKey}:AuthType", authTypeValue }
        });

        // Act
        var azureIdentityConfiguration = serviceProvider.GetRequiredService<IOptions<AzureIdentityConfiguration>>();
        var azureIdentityConfigurationValue = azureIdentityConfiguration.Value;
        
        // Assert
        Assert.NotNull(azureIdentityConfigurationValue);
        Assert.Equal(authTypeValue, azureIdentityConfigurationValue[authKey].AuthType);
    }

    [Fact]
    public void IOptions_AzureIdentityConfiguration_ThrowsOptionsValidationException_IfAuthTypeIsMissing()
    {
        // Arrange
        var authKey = "Default";
        var authTypeValue = Guid.NewGuid().ToString();

        // Act
        var act = () => BuildServiceProvider(new Dictionary<string, string?>
        {
            { $"{nameof(AzureIdentityConfiguration)}:{authKey}", authTypeValue }
        }).GetRequiredService<IOptions<AzureIdentityConfiguration>>().Value;

        // Assert
        var ex = Assert.Throws<OptionsValidationException>(act);
        Assert.Contains("EMPTY_IDENTITY_COLLECTION", ex.Message);
        Assert.Contains("MISSING_DEFAULT_CONFIGURATION", ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void IOptions_AzureIdentityConfiguration_ThrowsOptionsValidationException_IfAuthTypeIsEmpty(string? authType)
    {
        // Arrange
        var authKey = "Default";
        var serviceProvider = BuildServiceProvider(new Dictionary<string, string?>
        {
            { $"{nameof(AzureIdentityConfiguration)}:{authKey}:AuthType", authType }
        });

        // Act
        var act = () => serviceProvider.GetRequiredService<IAzureIdentity>();

        // Assert
        var ex = Assert.Throws<OptionsValidationException>(act);
        Assert.Contains("INVALID_AUTH_TYPE", ex.Message);
    }

    [Fact]
    public void IOptions_AzureIdentityConfiguration_ThrowsOptionsValidationException_IfDefaultConfigurationIsMissing()
    {
        // Arrange
        var authKey = "TestIdentity";
        var authTypeValue = Guid.NewGuid().ToString();

        //Act
        var act = () => BuildServiceProvider(new Dictionary<string, string?>
        {
            { $"{nameof(AzureIdentityConfiguration)}:{authKey}:AuthType", authTypeValue }
        }).GetRequiredService<IOptions<AzureIdentityConfiguration>>().Value;

        // Assert
        var ex = Assert.Throws<OptionsValidationException>(act);
        Assert.Contains("MISSING_DEFAULT_CONFIGURATION", ex.Message);
    }
}
