namespace Comharte.Core.Configuration;

public static class IConfigurationExtensions
{
    public static bool TryGetValue(this IConfiguration configuration, IEnumerable<string> keys, [MaybeNullWhen(false)] out string value)
    {
        for (int i = 0; i < keys.Count(); i++)
        {
            value = configuration.GetValue<string>(keys.ElementAt(i));

            if (value != null)
            {
                return true;
            }
        }

        value = null;
        return false;
    }

    public static bool TryGetValue(this IConfiguration configuration, string key, [MaybeNullWhen(false)] out string value)
        => configuration.TryGetValue([key], out value);

    public static string GetRequiredValue(this IConfiguration configuration, IEnumerable<string> keys)
        => _ = configuration.TryGetValue(keys, out var value)
            ? value
            : throw new ArgumentException($"Configuration missing key with value.");

    public static string GetRequiredValue(this IConfiguration configuration, string key)
        => configuration.GetRequiredValue([key]);

    public static bool TryGetSectionValue<T>(this IConfiguration configuration, string section, [MaybeNullWhen(false)] out T sectionValue)
    {
        sectionValue = configuration.GetSection(section).Get<T>();

        return sectionValue != null;
    }

    public static bool TryGetSectionValue<T>(this IConfiguration configuration, [MaybeNullWhen(false)] out T sectionValue)
    {
        sectionValue = configuration.GetSection(typeof(T).Name).Get<T>();

        return sectionValue != null;
    }

    public static T GetSectionValueOrDefault<T>(this IConfiguration configuration, T defaultValue)
        => _ = configuration.TryGetSectionValue<T>(out var sectionValue)
            ? sectionValue!
            : defaultValue;

    public static T GetRequiredSectionValue<T>(this IConfiguration configuration, string section)
        => _ = configuration.TryGetSectionValue<T>(section, out var sectionValue)
            ? sectionValue!
            : throw new ArgumentException($"Configuration missing section: {section}");

    public static T GetRequiredSectionValue<T>(this IConfiguration configuration)
        => GetRequiredSectionValue<T>(configuration, typeof(T).Name);
}