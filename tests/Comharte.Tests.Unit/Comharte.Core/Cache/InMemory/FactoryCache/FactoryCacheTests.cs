namespace Comharte.Tests.Unit.Comharte.Core.Cache.InMemory.FactoryCache;

public class FactoryCacheTests
{
    private class TestComponent
    {
        public int Value { get; set; }
    }

    private class TestComponentBuilder : IFactoryCacheComponentBuilder<TestComponent, string>
    {
        public int CreateCount { get; private set; }
        public Func<TestComponent, bool>? IsValidFunc { get; set; }

        public TestComponent Create(string key)
        {
            CreateCount++;
            return new TestComponent { Value = CreateCount };
        }

        public bool IsValid(TestComponent component)
        {
            return IsValidFunc?.Invoke(component) ?? true;
        }
    }

    private FactoryCacheOptions CreateOptions()
    {
        return new FactoryCacheOptions
        {
            CleanUpTaskInterval = TimeSpan.FromMilliseconds(10),
            CancellationToken = CancellationToken.None
        };
    }

    [Fact]
    public void Obtain_ReturnsSameComponent_IfValid()
    {
        // Arrange
        var builder = new TestComponentBuilder();
        var cache = new FactoryCache<TestComponent, string>(builder, CreateOptions());

        // Act
        var component1 = cache.Obtain("A");
        var component2 = cache.Obtain("A");

        // Assert
        Assert.Same(component1, component2);
        Assert.Equal(1, builder.CreateCount);
    }

    [Fact]
    public void Obtain_RecreatesComponent_IfInvalid()
    {
        // Arrange
        var builder = new TestComponentBuilder
        {
            IsValidFunc = c => c.Value < 2 // Only first is valid
        };
        var cache = new FactoryCache<TestComponent, string>(builder, CreateOptions());

        // Act
        var component1 = cache.Obtain("A");
        // Invalidate the component
        builder.IsValidFunc = c => false;
        var component2 = cache.Obtain("A");

        // Assert
        Assert.NotSame(component1, component2);
        Assert.Equal(2, builder.CreateCount);
    }

    [Fact]
    public void Obtain_CreatesComponent_IfNotExists()
    {
        // Arrange
        var builder = new TestComponentBuilder();
        var cache = new FactoryCache<TestComponent, string>(builder, CreateOptions());

        // Act
        var component = cache.Obtain("B");

        // Assert
        Assert.NotNull(component);
        Assert.Equal(1, builder.CreateCount);
    }

    [Fact]
    public void Obtain_DifferentKeys_CreateDifferentComponents()
    {
        // Arrange
        var builder = new TestComponentBuilder();
        var cache = new FactoryCache<TestComponent, string>(builder, CreateOptions());

        // Act
        var componentA = cache.Obtain("A");
        var componentB = cache.Obtain("B");

        // Assert
        Assert.NotSame(componentA, componentB);
        Assert.Equal(2, builder.CreateCount);
    }
}