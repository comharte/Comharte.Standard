namespace Comharte.Core.Reflection;

public static class ObjectPropertyAndFieldExtensions
{
    public static bool TryGetStaticValue(this Type type, string fieldPropertyName, [MaybeNullWhen(false)] out object? value)
    {
        // Try to get as property first
        var property = type.GetProperty(fieldPropertyName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        if (property?.CanRead == true)
        {
            value = property.GetValue(null);
            return true;
        }

        // Try to get as field (including constants)
        var field = type.GetField(fieldPropertyName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        if (field != null)
        {
            value = field.GetValue(null);
            return true;
        }

        value = null;
        return false;
    }
}