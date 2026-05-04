namespace Comharte.Tests.Unit.Comharte.Core.Security.Identity;

public class IdentityTests
{
    private static SecurityIdentity CreateClaimsPrincipal(Dictionary<string, string>? claims = null)
    {
        var identity = new ClaimsIdentity();
        if (claims != null)
        {
            foreach (var claim in claims)
            {
                identity.AddClaim(new Claim(claim.Key, claim.Value));
            }
        }
        return new SecurityIdentity(new ClaimsPrincipal(identity));
    }

    [Fact]
    public void Identity_ParsesClaimsCorrectly()
    {
        var globalId = Guid.NewGuid();
        var claims = new Dictionary<string, string>
        {
            { IdentityClaimTypes.GLOBAL_ID, globalId.ToString() },
            { IdentityClaimTypes.IDENTITY_TYPE, IdentityType.USER.ToString() },
            { "custom", "value" }
        };

        var identity = CreateClaimsPrincipal(claims);

        Assert.Equal(globalId, identity.GlobalId);
        Assert.Equal(IdentityType.USER, identity.IdentityType);
        Assert.Equal("value", identity["custom"]);
        Assert.True(identity.ContainsKey("custom"));
        Assert.Equal(3, identity.Count);
    }

    [Fact]
    public void Identity_Throws_WhenGlobalIdMissing()
    {
        var claims = new Dictionary<string, string>
        {
            { IdentityClaimTypes.IDENTITY_TYPE, IdentityType.USER.ToString() }
        };

        var ex = Assert.Throws<IdentityException>(() => CreateClaimsPrincipal(claims));
        Assert.Contains(IdentityClaimTypes.GLOBAL_ID.ToUpperInvariant(), ex.Message);
    }

    [Fact]
    public void Identity_Throws_WhenIdentityTypeMissing()
    {
        var claims = new Dictionary<string, string>
        {
            { IdentityClaimTypes.GLOBAL_ID, Guid.NewGuid().ToString() }
        };

        var ex = Assert.Throws<IdentityException>(() => CreateClaimsPrincipal(claims));
        Assert.Contains(IdentityClaimTypes.IDENTITY_TYPE.ToUpperInvariant(), ex.Message);
    }

    [Fact]
    public void Identity_Throws_WhenIdentityTypeInvalid()
    {
        var claims = new Dictionary<string, string>
        {
            { IdentityClaimTypes.GLOBAL_ID, Guid.NewGuid().ToString() },
            { IdentityClaimTypes.IDENTITY_TYPE, "INVALID_TYPE" }
        };

        var ex = Assert.Throws<IdentityException>(() => CreateClaimsPrincipal(claims));
        Assert.Contains("INVALID IDENTITY TYPE", ex.Message);
    }

    [Fact]
    public void Identity_Throws_WhenMultipleGlobalIdClaims()
    {
        var globalId = Guid.NewGuid().ToString();
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(IdentityClaimTypes.GLOBAL_ID, globalId),
            new Claim(IdentityClaimTypes.GLOBAL_ID, globalId),
            new Claim(IdentityClaimTypes.IDENTITY_TYPE, IdentityType.USER.ToString())
        });

        var principal = new ClaimsPrincipal(identity);
        var ex = Assert.Throws<IdentityException>(() => new SecurityIdentity(principal));
        Assert.Contains("EXPECTED EXACTLY ONE CLAIM", ex.Message);
    }

    [Fact]
    public void TryGetValue_ReturnsTrueAndValue_WhenKeyExists()
    {
        var claims = new Dictionary<string, string>
        {
            { IdentityClaimTypes.GLOBAL_ID, Guid.NewGuid().ToString() },
            { IdentityClaimTypes.IDENTITY_TYPE, IdentityType.USER.ToString() },
            { "custom", "customValue" }
        };

        var identity = CreateClaimsPrincipal(claims);
        var found = identity.TryGetValue("custom", out var value);

        Assert.True(found);
        Assert.Equal("customValue", value);
    }

    [Fact]
    public void TryGetValue_ReturnsFalse_WhenKeyDoesNotExist()
    {
        var claims = new Dictionary<string, string>
        {
            { IdentityClaimTypes.GLOBAL_ID, Guid.NewGuid().ToString() },
            { IdentityClaimTypes.IDENTITY_TYPE, IdentityType.USER.ToString() }
        };

        var identity = CreateClaimsPrincipal(claims);
        var found = identity.TryGetValue("missing", out var value);

        Assert.False(found);
        Assert.Equal(StringValues.Empty, value);
    }

    [Fact]
    public void Keys_And_Values_ExposeClaims()
    {
        var claims = new Dictionary<string, string>
        {
            { IdentityClaimTypes.GLOBAL_ID, Guid.NewGuid().ToString() },
            { IdentityClaimTypes.IDENTITY_TYPE, IdentityType.USER.ToString() },
            { "custom", "customValue" }
        };

        var identity = CreateClaimsPrincipal(claims);

        Assert.Contains("custom", identity.Keys);
        Assert.Contains(identity["custom"], identity.Values);
    }
}