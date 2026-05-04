using Comharte.Core.Exceptions.Extensions;

namespace Comharte.Tests.Unit.Comharte.Core.Exceptions;

public class ServiceExceptionTests
{
    [Fact]
    public void ServiceException_StoresMessage()
    {
        var ex = new ServiceException("something went wrong");

        Assert.Equal("something went wrong", ex.Message);
        Assert.Empty(ex.MessageParameters);
    }

    [Fact]
    public void ServiceException_StoresMessageParameters()
    {
        var parameters = new Dictionary<string, string> { { "field", "value" } };
        var ex = new ServiceException("msg", parameters);

        Assert.Equal("value", ex.MessageParameters["field"]);
    }

    [Fact]
    public void ServiceException_StoresInnerException()
    {
        var inner = new Exception("inner");
        var ex = new ServiceException("outer", inner);

        Assert.Equal(inner, ex.InnerException);
    }

    [Fact]
    public void ServiceException_MessageParameters_AreImmutable()
    {
        var parameters = new Dictionary<string, string> { { "key", "val" } };
        var ex = new ServiceException("msg", parameters);
        parameters["key"] = "changed";

        Assert.Equal("val", ex.MessageParameters["key"]);
    }

    [Fact]
    public void NotFoundException_IsServiceException()
    {
        var ex = new NotFoundException("not found");
        Assert.IsAssignableFrom<ServiceException>(ex);
    }

    [Fact]
    public void AccessDeniedException_IsServiceException()
    {
        var ex = new AccessDeniedException("denied");
        Assert.IsAssignableFrom<ServiceException>(ex);
    }

    [Fact]
    public void UnauthorizedException_IsServiceException()
    {
        var ex = new UnauthorizedException("unauthorized");
        Assert.IsAssignableFrom<ServiceException>(ex);
    }

    [Fact]
    public void InvalidRequestException_IsServiceException()
    {
        var ex = new InvalidRequestException("invalid");
        Assert.IsAssignableFrom<ServiceException>(ex);
    }

    [Fact]
    public void ConfigurationException_IsException()
    {
        var ex = new ConfigurationException("bad config");
        Assert.IsAssignableFrom<Exception>(ex);
        Assert.Equal("bad config", ex.Message);
    }

    [Fact]
    public void MakeTransactional_And_IsTransactional_RoundTrip()
    {
        var ex = new ServiceException("msg");
        Assert.False(ex.IsTransactional());

        ex.MakeTransactional();

        Assert.True(ex.IsTransactional());
    }

    [Fact]
    public void IsTransactional_ReturnsFalse_ForPlainException()
    {
        var ex = new Exception("plain");
        Assert.False(ex.IsTransactional());
    }

    [Theory]
    [InlineData(5, 1, 10, 5)]
    [InlineData(1, 1, 10, 1)]
    [InlineData(10, 1, 10, 10)]
    public void ThrowIfOutOfRange_ReturnsValue_WhenInRange(int value, int min, int max, int expected)
    {
        var result = value.ThrowIfOutOfRange(min, max, "param");
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(0, 1, 10)]
    [InlineData(11, 1, 10)]
    public void ThrowIfOutOfRange_Throws_WhenOutOfRange(int value, int min, int max)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => value.ThrowIfOutOfRange(min, max, "param"));
    }

    [Theory]
    [InlineData("hello")]
    [InlineData("  x  ")]
    public void ThrowIfNullOrEmpty_ReturnsValue_WhenNotEmpty(string value)
    {
        var result = value.ThrowIfNullOrEmpty("param");
        Assert.Equal(value, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ThrowIfNullOrEmpty_Throws_WhenNullOrWhitespace(string? value)
    {
        Assert.Throws<ArgumentException>(() => value.ThrowIfNullOrEmpty("param"));
    }
}
