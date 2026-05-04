namespace Comharte.Tests.Unit.Comharte.Core.DependencyInjection;

public class ServiceCollectionExtensionsTests
{
    private interface ITestService { }
    private sealed class TestService : ITestService { }

    [Fact]
    public void IsRegistered_ReturnsTrue_WhenServiceIsRegistered()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITestService, TestService>();

        Assert.True(services.IsRegistered<ITestService>());
    }

    [Fact]
    public void IsRegistered_ReturnsFalse_WhenServiceIsNotRegistered()
    {
        var services = new ServiceCollection();

        Assert.False(services.IsRegistered<ITestService>());
    }

    [Fact]
    public void IsRegistered_ReturnsTrue_WhenServiceIsRegisteredWithLifetime()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITestService, TestService>();

        Assert.True(services.IsRegistered<ITestService>(ServiceLifetime.Singleton));
    }

    [Fact]
    public void IsRegistered_ReturnsFalse_WhenServiceIsNotRegisteredWithLifetime()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITestService, TestService>();

        Assert.False(services.IsRegistered<ITestService>(ServiceLifetime.Scoped));
    }

    [Fact]
    public void ThrowIfRegistered_Throws_WhenServiceIsRegistered()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITestService, TestService>();

        Assert.Throws<ConfigurationException>(() => services.ThrowIfRegistered<ITestService>());
    }

    [Fact]
    public void ThrowIfRegistered_DoesNotThrow_WhenServiceIsNotRegistered()
    {
        var services = new ServiceCollection();

        services.ThrowIfRegistered<ITestService>();
    }

    [Fact]
    public void ThrowIfRegistered_WithLifetime_Throws_WhenServiceIsRegisteredWithLifetime()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITestService, TestService>();

        Assert.Throws<ConfigurationException>(() => services.ThrowIfRegistered<ITestService>(ServiceLifetime.Singleton));
    }

    [Fact]
    public void ThrowIfRegistered_WithLifetime_DoesNotThrow_WhenServiceIsNotRegisteredWithLifetime()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITestService, TestService>();

        services.ThrowIfRegistered<ITestService>(ServiceLifetime.Scoped);
    }

    [Fact]
    public void ThrowIfDependencyNotRegistered_Throws_WhenServiceIsNotRegistered()
    {
        var services = new ServiceCollection();

        Assert.Throws<ConfigurationException>(() => services.ThrowIfDependencyNotRegistered<ITestService>());
    }

    [Fact]
    public void ThrowIfDependencyNotRegistered_DoesNotThrow_WhenServiceIsRegistered()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITestService, TestService>();

        services.ThrowIfDependencyNotRegistered<ITestService>();
    }

    [Fact]
    public void ThrowIfDependencyNotRegistered_WithLifetime_Throws_WhenServiceIsNotRegisteredWithLifetime()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITestService, TestService>();

        Assert.Throws<ConfigurationException>(() => services.ThrowIfDependencyNotRegistered<ITestService>(ServiceLifetime.Scoped));
    }

    [Fact]
    public void ThrowIfDependencyNotRegistered_WithLifetime_DoesNotThrow_WhenServiceIsRegisteredWithLifetime()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITestService, TestService>();

        services.ThrowIfDependencyNotRegistered<ITestService>(ServiceLifetime.Singleton);
    }
}
