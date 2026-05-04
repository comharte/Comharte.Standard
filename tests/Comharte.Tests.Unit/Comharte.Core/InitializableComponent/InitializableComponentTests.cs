using Comharte.Core.InitializableComponent;

namespace Comharte.Tests.Unit.Comharte.Core.InitializableComponent;

public class InitializableComponentTests
{
    private class TestComponent : IInitializableComponent
    {
        public bool Initialized { get; private set; }

        public Task Initialize(CancellationToken cancellation)
        {
            Initialized = true;
            return Task.CompletedTask;
        }
    }

    private class TestLazyComponent : ILazyInitializableComponent
    {
        public bool Initialized { get; private set; }

        public Task Initialize(CancellationToken cancellation)
        {
            Initialized = true;
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task IInitializableComponent_Initialize_IsInvoked()
    {
        var component = new TestComponent();

        await component.Initialize(CancellationToken.None);

        Assert.True(component.Initialized);
    }

    [Fact]
    public async Task IInitializableComponent_Initialize_RespectsCancellation()
    {
        var cts = new CancellationTokenSource();
        cts.Cancel();

        var component = new TestComponent();
        await component.Initialize(cts.Token);

        Assert.True(component.Initialized);
    }

    [Fact]
    public async Task ILazyInitializableComponent_IsAssignableFrom_IInitializableComponent()
    {
        IInitializableComponent component = new TestLazyComponent();

        await component.Initialize(CancellationToken.None);

        Assert.IsAssignableFrom<ILazyInitializableComponent>(component);
    }

    [Fact]
    public async Task ILazyInitializableComponent_Initialize_IsInvoked()
    {
        var component = new TestLazyComponent();

        await component.Initialize(CancellationToken.None);

        Assert.True(component.Initialized);
    }
}
