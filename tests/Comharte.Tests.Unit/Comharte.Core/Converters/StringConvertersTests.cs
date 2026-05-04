namespace Comharte.Tests.Unit.Comharte.Core.Converters;

public class StringConvertersTests
{
    [Theory]
    [InlineData("42", 42)]
    [InlineData("-7", -7)]
    public void Convert_Int_Success(string input, int expected)
    {
        var result = input.Convert<int>();
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("1234567890123", 1234567890123L)]
    [InlineData("-9876543210", -9876543210L)]
    public void Convert_Long_Success(string input, long expected)
    {
        var result = input.Convert<long>();
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("False", false)]
    public void Convert_Bool_Success(string input, bool expected)
    {
        var result = input.Convert<bool>();
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("2024-06-01", 2024, 6, 1)]
    [InlineData("2000-01-01", 2000, 1, 1)]
    public void Convert_DateTime_Success(string input, int year, int month, int day)
    {
        var result = input.Convert<DateTime>();
        Assert.Equal(year, result.Year);
        Assert.Equal(month, result.Month);
        Assert.Equal(day, result.Day);
    }

    [Fact]
    public void Convert_Guid_Success()
    {
        var guid = Guid.NewGuid();
        var result = guid.ToString().Convert<Guid>();
        Assert.Equal(guid, result);
    }

    [Theory]
    [InlineData("hello")]
    [InlineData("")]
    public void Convert_String_Success(string input)
    {
        var result = input.Convert<string>();
        Assert.Equal(input, result);
    }

    [Theory]
    [InlineData("3.14", 3.14)]
    [InlineData("-2.5", -2.5)]
    public void Convert_Double_Success(string input, double expected)
    {
        var result = input.Convert<double>();
        Assert.Equal(expected, result, 5);
    }

    [Fact]
    public void Convert_UnsupportedType_ThrowsConverterExceptionNotFoundException()
    {
        Assert.Throws<ConverterExceptionNotFoundException<string, float>>(() => "1.23".Convert<float>());
    }

    [Theory]
    [InlineData("42", true, 42)]
    [InlineData("notanint", false, 0)]
    public void TryConvert_Int_ReturnsExpectedResult(string input, bool expectedSuccess, int expectedValue)
    {
        var success = input.TryConvert<int>(out var value);
        Assert.Equal(expectedSuccess, success);
        if (success)
            Assert.Equal(expectedValue, value);
    }

    [Theory]
    [InlineData("true", true, true)]
    [InlineData("notabool", false, false)]
    public void TryConvert_Bool_ReturnsExpectedResult(string input, bool expectedSuccess, bool expectedValue)
    {
        var success = input.TryConvert<bool>(out var value);
        Assert.Equal(expectedSuccess, success);
        if (success)
            Assert.Equal(expectedValue, value);
    }

    [Fact]
    public void CreateConverter_UnsupportedType_ThrowsConverterExceptionNotFoundException()
    {
        Assert.Throws<ConverterExceptionNotFoundException<string, float>>(() => StringConverter.CreateConverter<float>());
    }

    [Fact]
    public void CreateConverter_SupportedType_ReturnsConverter()
    {
        var converter = StringConverter.CreateConverter<int>();
        Assert.NotNull(converter);
        Assert.True(converter.TryConvert("123", out var value));
        Assert.Equal(123, value);
    }
}