namespace Comharte.Service.Hosting.Endpoints.Security.Authentication;

internal class ClaimsTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity identity)
        {
            throw new UnauthorizedException("Could not transform claims.");
        }

        var globalId = principal.FirstOrDefaultClaimValue(StringConverter.CreateConverter<Guid?>(), SecurityConstants.WellKnownClaimTypes.GlobalId)?.ToString();
        if (!string.IsNullOrWhiteSpace(globalId))
        {
            SetClaims(identity, IdentityClaimTypes.GLOBAL_ID, globalId);
        }

        var name = principal.Identity.Name ?? principal.FirstOrDefaultClaimValue(StringConverter.CreateConverter<string?>(), SecurityConstants.WellKnownClaimTypes.Name);
        if (!string.IsNullOrWhiteSpace(name))
        {
            SetClaims(identity, IdentityClaimTypes.NAME, name);
        }

        var email = principal.FirstOrDefaultClaimValue(StringConverter.CreateConverter<string?>(), SecurityConstants.WellKnownClaimTypes.Email);
        if (!string.IsNullOrWhiteSpace(email))
        {
            SetClaims(identity, IdentityClaimTypes.EMAIL, email);
        }

        var groups = principal.SearchClaimValues(StringConverter.CreateConverter<string>(), SecurityConstants.WellKnownClaimTypes.Group);
        SetClaims(identity, IdentityClaimTypes.GROUP, [.. groups]);

        var roles = principal.SearchClaimValues(StringConverter.CreateConverter<string>(), SecurityConstants.WellKnownClaimTypes.Role);
        SetClaims(identity, IdentityClaimTypes.ROLE, [.. roles]);

        var permissions = principal.SearchClaimValues(StringConverter.CreateConverter<string>(), SecurityConstants.WellKnownClaimTypes.Permission);
        SetClaims(identity, IdentityClaimTypes.PERMISSION, [.. permissions]);

        var organizations = principal.SearchClaimValues(StringConverter.CreateConverter<string>(), SecurityConstants.WellKnownClaimTypes.Organization);
        SetClaims(identity, IdentityClaimTypes.ORGANIZATION, [.. organizations]);

        var subscriptions = principal.SearchClaimValues(StringConverter.CreateConverter<string>(), SecurityConstants.WellKnownClaimTypes.Subscription);
        SetClaims(identity, IdentityClaimTypes.SUBSCRIPTION, [.. subscriptions]);

        return Task.FromResult(principal);
    }

    private static void SetClaims(ClaimsIdentity claimsIdentity, string claimType, params string[] claimValues)
    {
        foreach (var claim in claimsIdentity.FindAll(claimType).ToList())
        {
            claimsIdentity.RemoveClaim(claim);
        }

        foreach (var claimValue in claimValues)
        {
            claimsIdentity.AddClaim(new Claim(claimType, claimValue));
        }
    }
}