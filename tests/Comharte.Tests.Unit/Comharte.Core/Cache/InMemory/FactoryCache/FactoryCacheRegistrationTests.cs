namespace Comharte.Tests.Unit.Comharte.Core.Cache.InMemory.FactoryCache;

public class FactoryCacheRegistrationTests
{
    private class DummyComponent
    { }

    private class DummyBuilder : IFactoryCacheComponentBuilder<DummyComponent, string>
    {
        public DummyComponent Create(string key) => new DummyComponent();

        public bool IsValid(DummyComponent component) => true;
    }

    private class DummyHostApplicationLifetime : IHostApplicationLifetime
    {
        public CancellationToken ApplicationStarted => CancellationToken.None;
        public CancellationToken ApplicationStopping => CancellationToken.None;
        public CancellationToken ApplicationStopped => CancellationToken.None;

        public void StopApplication()
        {
            throw new NotImplementedException();
        }
    }

    [Fact]
    public void AddFactoryCache_RegistersRequiredServices()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddSingleton<IHostApplicationLifetime, DummyHostApplicationLifetime>();

        // Act
        services.AddFactoryCache<DummyComponent, string, DummyBuilder>();

        var provider = services.BuildServiceProvider();

        var cache = provider.GetService<IFactoryCache<DummyComponent, string>>();
        var builder = provider.GetService<IFactoryCacheComponentBuilder<DummyComponent, string>>();
        var options = provider.GetService<FactoryCacheOptions>();

        // Assert
        Assert.NotNull(cache);
        Assert.NotNull(builder);
        Assert.NotNull(options);
        Assert.IsType<FactoryCache<DummyComponent, string>>(cache);
        Assert.IsType<DummyBuilder>(builder);
        Assert.Equal(TimeSpan.FromMinutes(3), options.CleanUpTaskInterval);
    }

    [Fact]
    public void AddFactoryCache_DoesNotRegisterOptionsTwice()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddSingleton<IHostApplicationLifetime, DummyHostApplicationLifetime>();
        var customOptions = new FactoryCacheOptions { CleanUpTaskInterval = TimeSpan.FromSeconds(10) };

        // Act
        services.AddSingleton(customOptions);
        services.AddFactoryCache<DummyComponent, string, DummyBuilder>();

        var provider = services.BuildServiceProvider();
        var options = provider.GetService<FactoryCacheOptions>();

        // Assert
        Assert.Same(customOptions, options);
    }
}