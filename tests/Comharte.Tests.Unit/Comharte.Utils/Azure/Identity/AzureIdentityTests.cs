namespace Comharte.Tests.Unit.Comharte.Utils.Azure.Identity;

public class AzureIdentityTests
{
    private AzureIdentityConfiguration.IdentityModel CreateConfig(string authType, string tenantId = "tenant", string clientId = "client", string certPath = "File|path|password")
        => new AzureIdentityConfiguration.IdentityModel
        {
            AuthType = authType,
            TenantId = tenantId,
            ClientId = clientId,
            ClientCertificatePath = certPath
        };

    private AzureIdentityOptions CreateOptions()
        => new AzureIdentityOptions();

    [Fact]
    public void Constructor_Throws_WhenAuthTypeIsUnsupported()
    {
        var config = CreateConfig("UnknownAuthType");
        var options = CreateOptions();

        var ex = Assert.Throws<ConfigurationException>(() => new AzureIdentity(config, options));
        Assert.Contains("Unsupported AuthType", ex.Message);
    }

    [Theory]
    [InlineData("Workload", "", "client", "TenantId")]
    [InlineData("Workload", "tenant", "", "ClientId")]
    public void WorkloadIdentity_Throws_WhenRequiredPropertyIsMissing(string authType, string tenantId, string clientId, string expectedProperty)
    {
        var config = CreateConfig(authType, tenantId, clientId);
        var options = CreateOptions();

        var ex = Assert.Throws<ConfigurationException>(() => new AzureIdentity(config, options));
        Assert.Contains($"{expectedProperty} cannot be null or empty", ex.Message);
    }

    [Theory]
    [InlineData("", "client", "File|path|password")]
    [InlineData("tenant", "", "File|path|password")]
    [InlineData("tenant", "client", "")]
    public void ClientCertificate_Throws_WhenRequiredPropertyIsMissing(string tenantId, string clientId, string certPath)
    {
        var config = CreateConfig("ClientCertificate", tenantId, clientId, certPath);
        var options = CreateOptions();

        Assert.Throws<ConfigurationException>(() => new AzureIdentity(config, options));
    }

    [Fact]
    public void Credentials_Property_ReturnsDefaultAzureCredential()
    {
        var config = CreateConfig("Default");
        var options = CreateOptions();

        var identity = new AzureIdentity(config, options);

        Assert.IsType<DefaultAzureCredential>(identity.Credentials);
    }

    [Fact]
    public void Credentials_Property_ReturnsWorkloadIdentityCredential()
    {
        var config = CreateConfig("Workload", "tenant", "client");
        var options = CreateOptions();

        var identity = new AzureIdentity(config, options);

        Assert.IsType<WorkloadIdentityCredential>(identity.Credentials);
    }

    [Fact]
    public void Credentials_Property_ReturnsManagedIdentityCredential()
    {
        var config = CreateConfig("Managed", "tenant", "client");
        var options = CreateOptions();

        var identity = new AzureIdentity(config, options);

        Assert.IsType<ManagedIdentityCredential>(identity.Credentials);
    }
}