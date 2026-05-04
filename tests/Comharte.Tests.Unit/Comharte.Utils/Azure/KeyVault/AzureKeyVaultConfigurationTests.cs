namespace Comharte.Tests.Unit.Comharte.Utils.Azure.KeyVault;

public class AzureKeyVaultConfigurationTests
{
    [Fact]
    public void GetValidators_ReturnsDictionaryWithEmptyVaultUriValidator()
    {
        // Arrange
        var validators = AzureKeyVaultConfiguration.GetValidators();

        // Assert
        Assert.NotNull(validators);
        Assert.True(validators.ContainsKey("EMPTY_VAULT_URI"));
        Assert.True(validators.ContainsKey("EMPTY_VAULT_KEY"));
    }

    [Fact]
    public void EMPTY_VAULT_URI_Validator_ReturnsTrue_WhenAnyVaultUriIsEmpty()
    {
        // Arrange
        var config = new AzureKeyVaultConfiguration();
        config.Add("c1", new() { VaultUri = "", Prefixes = ["prefix1"] });
        config.Add("c2", new() { VaultUri = "https://vault1.vault.azure.net", Prefixes = ["prefix1"] });

        var validator = AzureKeyVaultConfiguration.GetValidators()["EMPTY_VAULT_URI"];

        // Act
        var result = validator(config);

        // Assert — validator returns false when any URI is empty (validation fails)
        Assert.False(result);
    }

    [Fact]
    public void EMPTY_VAULT_URI_Validator_ReturnsTrue_WhenAllVaultUrisAreNonEmpty()
    {
        // Arrange
        var config = new AzureKeyVaultConfiguration();
        config.Add("c1", new() { VaultUri = "https://vault1.vault.azure.net", Prefixes = ["prefix1"] });
        config.Add("c2", new() { VaultUri = "https://vault2.vault.azure.net", Prefixes = ["prefix1"] });

        var validator = AzureKeyVaultConfiguration.GetValidators()["EMPTY_VAULT_URI"];

        // Act
        var result = validator(config);

        // Assert — validator returns true when all URIs are non-empty (validation passes)
        Assert.True(result);
    }
}