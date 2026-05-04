namespace Comharte.Core.Security;

public static class ClaimsExtensions
{
    public static List<TValueType> SearchClaims<TValueType>(this IEnumerable<Claim> claims, params string[] claimTypes)
    {
        var convertedClaims = new List<TValueType>();

        foreach (var claim in claims.Where(c => claimTypes.Contains(c.Type, StringComparer.OrdinalIgnoreCase)))
        {
            if (StringConverter.TryConvert<TValueType>(claim.Value, out var convertedValue))
            {
                convertedClaims.Add(convertedValue);
            }
        }

        return convertedClaims;
    }
}