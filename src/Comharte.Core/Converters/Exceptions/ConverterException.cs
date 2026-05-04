namespace Comharte.Core.Converters.Exceptions;

public class ConverterException : Exception
{
    private static string GetSourceValue(object? source, bool serializeSource = false)
        => source is null || !serializeSource
            ? source?.ToString() ?? string.Empty
            : JsonSerializer.Serialize(source);

    public ConverterException(string sourceType, string targetType, object? source, bool serializeSource = false)
        : base($"Failed to convert: '{GetSourceValue(source, serializeSource)}' from: {sourceType} to: {targetType}.")
    { }
}

public class ConverterException<TSource, TTarget> : ConverterException
{
    public ConverterException(object? source, bool serializeSource = false)
        : base(typeof(TSource).Name, typeof(TTarget).Name, source, serializeSource)
    { }
}