namespace Comharte.Core.Converters;

public static class StringConverter
{
    private static readonly Dictionary<Type, object> _converters = new()
    {
        { typeof(Guid), new StringGuidConverter() },
        { typeof(int), new StringIntConverter() },
        { typeof(long), new StringLongConverter() },
        { typeof(bool), new StringBoolConverter() },
        { typeof(DateTime), new StringDateTimeConverter() },
        { typeof(double), new StringDoubleConverter() },
        { typeof(string), new StringStringConverter() }
    };

    public static IConverter<string, TTarget> CreateConverter<TTarget>()
    {
        if (!_converters.TryGetValue(typeof(TTarget), out var converterObj)
            || converterObj is not IConverter<string, TTarget> converter)
        {
            throw new ConverterExceptionNotFoundException<string, TTarget>();
        }

        return converter;
    }

    public static TTarget Convert<TTarget>(this string value)
        => CreateConverter<TTarget>().Convert(value);

    public static bool TryConvert<TTarget>(this string value, [MaybeNullWhen(false)] out TTarget result)
        => CreateConverter<TTarget>().TryConvert(value, out result);
}

public class StringGuidConverter : IConverter<string, Guid>
{
    public Guid Convert(string source)
        => Guid.Parse(source);

    public bool TryConvert(string source, [MaybeNullWhen(false)] out Guid value)
        => Guid.TryParse(source, out value);
}

public class StringIntConverter : IConverter<string, int>
{
    public int Convert(string source)
        => int.Parse(source);

    public bool TryConvert(string source, [MaybeNullWhen(false)] out int value)
        => int.TryParse(source, out value);
}

public class StringLongConverter : IConverter<string, long>
{
    public long Convert(string source)
        => long.Parse(source);

    public bool TryConvert(string source, [MaybeNullWhen(false)] out long value)
        => long.TryParse(source, out value);
}

public class StringBoolConverter : IConverter<string, bool>
{
    public bool Convert(string source)
        => bool.Parse(source);

    public bool TryConvert(string source, [MaybeNullWhen(false)] out bool value)
        => bool.TryParse(source, out value);
}

public class StringDateTimeConverter : IConverter<string, DateTime>
{
    public DateTime Convert(string source)
        => DateTime.Parse(source);

    public bool TryConvert(string source, [MaybeNullWhen(false)] out DateTime value)
        => DateTime.TryParse(source, out value);
}

public class StringDoubleConverter : IConverter<string, double>
{
    public double Convert(string source)
        => double.Parse(source);

    public bool TryConvert(string source, [MaybeNullWhen(false)] out double value)
        => double.TryParse(source, out value);
}

public class StringStringConverter : IConverter<string, string>
{
    public string Convert(string source)
        => source;

    public bool TryConvert(string source, [MaybeNullWhen(false)] out string value)
    {
        value = source;
        return true;
    }
}