namespace Comharte.Tests.Unit.Comharte.Utils.Azure.KeyVault;

public class AzureKeyVaultSecretManagerTests
{
    private class TestKeyVaultSecret : KeyVaultSecret
    {
        public TestKeyVaultSecret(string name) : base(name, "dummyValue") { }
    }

    [Theory]
    [InlineData("prefix--My--Secret", "prefix", "My:Secret")]
    [InlineData("prefix--Another--Key", "prefix", "Another:Key")]
    [InlineData("prefix--JustAKey", "prefix", "JustAKey")]
    [InlineData("Other--Secret", "prefix", "Other--Secret")]
    [InlineData("NoPrefixKey", "prefix", "NoPrefixKey")]
    public void GetKey_RemovesPrefixAndReplacesDoubleDashWithDelimiter(string secretName, string prefix, string expectedKey)
    {
        // Arrange
        var secret = new TestKeyVaultSecret(secretName);
        var manager = new AzureKeyVaultSecretManager(prefix);

        // Act
        var key = manager.GetKey(secret);

        // Assert
        Assert.Equal(expectedKey, key);
    }

    [Theory]
    [InlineData("prefix-My--Secret", "")]
    [InlineData("My--Secret", "")]
    public void GetKey_HandlesEmptyPrefix(string secretName, string prefix)
    {
        // Arrange
        var secret = new TestKeyVaultSecret(secretName);
        var manager = new AzureKeyVaultSecretManager(prefix);

        // Act
        var key = manager.GetKey(secret);

        // Assert
        // Empty prefix becomes "--" — secrets not starting with "--" are returned unchanged
        Assert.Equal(secretName, key);
    }
}