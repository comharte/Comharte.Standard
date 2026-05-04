namespace Comharte.Core.Converters.Exceptions;

public class ConverterExceptionNotFoundException : Exception
{
    public ConverterExceptionNotFoundException(string sourceType, string targetType)
        : base($"Converter {sourceType} -> {targetType} not found.")
    { }
}

public class ConverterExceptionNotFoundException<TSource, TTarget> : ConverterExceptionNotFoundException
{
    public ConverterExceptionNotFoundException()
        : base(typeof(TSource).Name, typeof(TTarget).Name)
    { }
}