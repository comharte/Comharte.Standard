namespace Comharte.Core.Exceptions.Extensions;

public static class ExceptionsExtensions
{
    private const string TRANSACTIONAL_BEHAVIOR_KEY = "Comharte.Core.Exceptions.Extensions.TransactionalBehavior";

    public static void MakeTransactional(this Exception ex)
        => ex.Data[TRANSACTIONAL_BEHAVIOR_KEY] = true;

    public static bool IsTransactional(this Exception ex)
        => ex.Data.Contains(TRANSACTIONAL_BEHAVIOR_KEY) && ex.Data[TRANSACTIONAL_BEHAVIOR_KEY] is true;

    public static int ThrowIfOutOfRange(this int value, int minValue, int maxValue, string paramName)
    {
        if (value < minValue || value > maxValue)
        {
            throw new ArgumentOutOfRangeException(paramName, $"{paramName} value must be between {minValue} and {maxValue}. Actual: {value}");
        }

        return value;
    }

    public static string ThrowIfNullOrEmpty(this string? value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{paramName} cannot be null or empty.", paramName);
        }

        return value;
    }
}