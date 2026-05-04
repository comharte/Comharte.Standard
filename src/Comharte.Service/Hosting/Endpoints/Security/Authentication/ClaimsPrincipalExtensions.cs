namespace Comharte.Service.Hosting.Endpoints.Security.Authentication;

public static class ClaimsPrincipalExtensions
{
    public static Dictionary<string, List<string>> MapToProperties(this IEnumerable<Claim> claims, params string[] excludedClaimTypes)
    {
        var properties = new Dictionary<string, List<string>>();
        foreach (var claim in claims.Where(c => !excludedClaimTypes.Contains(c.Type)))
        {
            if (properties.TryGetValue(claim.Type, out var values))
            {
                values.Add(claim.Value);
            }
            else
            {
                properties.Add(claim.Type, [claim.Value]);
            }
        }
        return properties;
    }

    public static List<T> SearchClaimValues<T>(this ClaimsPrincipal principal,
        IConverter<string, T> converter,
        params string[] claimTypes)
    {
        var claimValues = new List<T>();

        foreach (var claims in claimTypes.SelectMany(claimType => principal.FindAll(claimType)))
        {
            if (converter.TryConvert(claims.Value, out var value))
            {
                claimValues.Add(value);
            }
        }

        return claimValues;
    }

    private static bool TryGetClaimValue<T>(this ClaimsPrincipal principal,
        IConverter<string, T> converter,
        bool singleRequired,
        out T value,
        params string[] claimTypes)
    {
        var claimValues = SearchClaimValues(principal, converter, claimTypes);

        if (claimValues.Count == 0)
        {
            value = default!;
            return false;
        }

        if (claimValues.Count > 1 && singleRequired)
        {
            throw new UnauthorizedException($"Multiple claims found for types: {string.Join(", ", claimTypes)}");
        }

        value = claimValues[0];
        return true;
    }

    public static T SingleClaimValue<T>(this ClaimsPrincipal principal,
        IConverter<string, T> converter,
        params string[] claimTypes)
        => TryGetClaimValue(principal, converter, true, out var value, claimTypes)
            ? value
            : throw new UnauthorizedException($"No claims found for types: {string.Join(", ", claimTypes)}");

    public static T FirstClaimValue<T>(this ClaimsPrincipal principal,
        IConverter<string, T> converter,
        params string[] claimTypes)
        => TryGetClaimValue(principal, converter, false, out var value, claimTypes)
            ? value
            : throw new UnauthorizedException($"No claims found for types: {string.Join(", ", claimTypes)}");

    public static T? SingleOrDefaultClaimValue<T>(this ClaimsPrincipal principal,
        IConverter<string, T> converter,
        params string[] claimTypes)
    {
        TryGetClaimValue(principal, converter, true, out var value, claimTypes);
        return value;
    }

    public static T? FirstOrDefaultClaimValue<T>(this ClaimsPrincipal principal,
        IConverter<string, T> converter,
        params string[] claimTypes)
    {
        TryGetClaimValue(principal, converter, false, out var value, claimTypes);
        return value;
    }
}