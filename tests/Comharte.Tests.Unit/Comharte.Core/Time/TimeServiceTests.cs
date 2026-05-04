namespace Comharte.Tests.Unit.Comharte.Core.Time;

public class TimeServiceTests
{
    [Fact]
    public void SystemDate_ReturnsDateFromFakeTimeProvider()
    {
        // Arrange
        var expectedDate = new DateTime(2024, 6, 1, 12, 0, 0, DateTimeKind.Utc);
        var fakeProvider = new FakeTimeProvider();
        fakeProvider.SetUtcNow(expectedDate);

        var service = new TimeService(fakeProvider);

        // Act
        var result = service.SystemDate();

        // Assert
        Assert.Equal(expectedDate, result);
    }
}