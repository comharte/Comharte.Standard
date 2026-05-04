namespace Comharte.Tests.Unit.Comharte.Core.Cache.InMemory.FactoryCache;

public class FactoryCacheDisposerTests
{
    private class DisposableComponent : IDisposable
    {
        public bool IsDisposed { get; private set; }
        public void Dispose() => IsDisposed = true;
    }

    private class AsyncDisposableComponent : IAsyncDisposable
    {
        public bool IsDisposed { get; private set; }
        public ValueTask DisposeAsync()
        {
            IsDisposed = true;
            return ValueTask.CompletedTask;
        }
    }

    private class NonDisposableComponent { }

    [Fact]
    public async Task Disposes_IDisposable_Component()
    {
        // Arrange
        var component = new DisposableComponent();
        using var cts = new CancellationTokenSource();
        var disposer = new FactoryCacheDisposer<DisposableComponent>(TimeSpan.FromMilliseconds(100), cts.Token);

        // Act
        disposer.Add(component);
        await Task.Delay(500); // Allow time for disposal

        // Assert
        Assert.True(component.IsDisposed);
        Assert.Equal(0, disposer.ComponentCount);

        // Cleanup
        cts.Cancel();
    }

    [Fact]
    public async Task Disposes_IAsyncDisposable_Component()
    {
        // Arrange
        var component = new AsyncDisposableComponent();
        using var cts = new CancellationTokenSource();
        var disposer = new FactoryCacheDisposer<AsyncDisposableComponent>(TimeSpan.FromMilliseconds(100), cts.Token);

        // Act
        disposer.Add(component);
        await Task.Delay(500); // Allow time for disposal

        // Assert
        Assert.True(component.IsDisposed);
        Assert.Equal(0, disposer.ComponentCount);

        // Cleanup
        cts.Cancel();
    }

    [Fact]
    public async Task DoesNotDispose_NonDisposable_Component()
    {
        // Arrange
        var component = new NonDisposableComponent();
        using var cts = new CancellationTokenSource();
        var disposer = new FactoryCacheDisposer<NonDisposableComponent>(TimeSpan.FromMilliseconds(100), cts.Token);

        // Act
        disposer.Add(component);
        await Task.Delay(500); // Allow time for disposal

        // Assert
        Assert.Equal(0, disposer.ComponentCount);

        // Cleanup
        cts.Cancel();
    }

    [Fact]
    public async Task MultipleComponents_AreDisposed()
    {
        // Arrange
        var component1 = new DisposableComponent();
        var component2 = new DisposableComponent();
        using var cts = new CancellationTokenSource();
        var disposer = new FactoryCacheDisposer<DisposableComponent>(TimeSpan.FromMilliseconds(100), cts.Token);

        // Act
        disposer.Add(component1);
        disposer.Add(component2);
        await Task.Delay(50); // Allow time for disposal

        // Assert
        Assert.True(component1.IsDisposed);
        Assert.True(component2.IsDisposed);
        Assert.Equal(0, disposer.ComponentCount);

        // Cleanup
        cts.Cancel();
    }
}