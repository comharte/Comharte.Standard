namespace Comharte.Tests.Unit.Comharte.Core.Time;

public class RegistrationTests
{
    [Fact]
    public void AddTime_RegistersTimeService_WhenNotAlreadyRegistered()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddTime();

        var provider = services.BuildServiceProvider();
        var timeService = provider.GetService<TimeService>();
        var iTimeService = provider.GetService<ITimeService>();

        // Assert
        Assert.NotNull(timeService);
        Assert.NotNull(iTimeService);
        Assert.Same(timeService, iTimeService);
    }

    [Fact]
    public void AddTime_DoesNotRegisterTimeService_WhenAlreadyRegistered()
    {
        // Arrange
        var services = new ServiceCollection();
        var mockTimeService = new Mock<TimeService>(new FakeTimeProvider());
        services.AddSingleton(mockTimeService.Object);

        // Act
        services.AddTime();

        var provider = services.BuildServiceProvider();
        var timeService = provider.GetService<TimeService>();

        // Assert
        Assert.Same(mockTimeService.Object, timeService);
    }

    [Fact]
    public void AddTime_UsesCustomOptions_WhenProvided()
    {
        // Arrange
        var services = new ServiceCollection();
        var timeToCheck = new DateTime(2024, 6, 1, 12, 0, 0, DateTimeKind.Utc);
        var customTimeProvider = new FakeTimeProvider();
        customTimeProvider.SetUtcNow(timeToCheck);

        // Act
        services.AddTime(options =>
        {
            options.TimeProvider = customTimeProvider;
        });

        var provider = services.BuildServiceProvider();
        var timeService = provider.GetService<TimeService>();

        // Assert
        Assert.NotNull(timeService);
        Assert.Equal(timeToCheck, timeService.SystemDate());
    }
}