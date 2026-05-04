namespace Comharte.Tests.Unit.Comharte.Utils.Azure.Identity;

public class AzureIdentityCertificateSourceTests
{
    [Fact]
    public void Constructor_Throws_WhenCertificatePathIsEmpty()
    {
        var ex = Assert.Throws<ConfigurationException>(() => new AzureIdentityCertificateSource(""));
        Assert.Contains("Certificate path is not valid", ex.Message);
    }

    [Fact]
    public void GetCertificate_Throws_WhenProviderIsNotSupported()
    {
        var source = new AzureIdentityCertificateSource("UnknownProvider|param1|param2");
        var options = new AzureIdentityOptions();

        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(options.DefaultIdentity?.Credentials));
        Assert.Contains("Certificate provider 'UnknownProvider' is not supported", ex.Message);
    }

    [Fact]
    public void GetFromFile_Throws_WhenParameterCountIsInvalid()
    {
        var source = new AzureIdentityCertificateSource("File|path|extraParam");
        var options = new AzureIdentityOptions();

        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(options.DefaultIdentity?.Credentials));
        Assert.Contains("File certificate provider requires 1 parameters", ex.Message);
    }

    [Fact]
    public void GetFromKeyVault_Throws_WhenDefaultIdentityIsNull()
    {
        var source = new AzureIdentityCertificateSource("KeyVault|url|certname");
        var options = new AzureIdentityOptions { DefaultIdentity = null };

        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(options.DefaultIdentity?.Credentials));
        Assert.Contains("KeyVault certificate provider requires a default identity", ex.Message);
    }

    [Fact]
    public void GetFromKeyVault_Throws_WhenParameterCountIsInvalid()
    {
        var options = new AzureIdentityOptions { DefaultIdentity = null };
        var source = new AzureIdentityCertificateSource("KeyVault|onlyoneparam");

        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(options.DefaultIdentity?.Credentials));
        Assert.Contains("KeyVault certificate provider requires 2 parameters", ex.Message);
    }

    [Fact]
    public void GetFromStore_Throws_WhenParameterCountIsInvalid()
    {
        var source = new AzureIdentityCertificateSource("Store|onlyoneparam");
        var options = new AzureIdentityOptions();

        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(options.DefaultIdentity?.Credentials));
        Assert.Contains("Store certificate provider requires 2 parameters", ex.Message);
    }

    [Fact]
    public void GetFromStore_Throws_WhenStoreLocationIsInvalid()
    {
        var source = new AzureIdentityCertificateSource("Store|InvalidLocation|Thumbprint");
        var options = new AzureIdentityOptions();

        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(options.DefaultIdentity?.Credentials));
        Assert.Contains("Store location 'InvalidLocation' is not valid", ex.Message);
    }
}