namespace Comharte.Service.Hosting.Endpoints.Security.Authentication;

public static class SecurityConstants
{
    public static class Schemes
    {
        public const string BASIC = "Basic";

        public const string BEARER = JwtBearerDefaults.AuthenticationScheme;
    }

    public static class WellKnownClaimTypes
    {
        public static readonly string[] GlobalId = { "globalId", "global_id", "sub", "oid" };

        public static readonly string[] Email = { "email", "emails" };

        public static readonly string[] Name = { "name", "displayName", "display_name" };

        public static readonly string[] Role = { "role", "roles" };

        public static readonly string[] Permission = { "permission", "permissions" };

        public static readonly string[] Group = { "group", "groups" };

        public static readonly string[] Audience = { "aud", "audience" };

        public static readonly string[] Organization = { "organization", "organizations" };

        public static readonly string[] Subscription = { "subscription", "subscriptions" };
    }

    public static class WellKnownRoles
    {
        public const string BASIC = "Basic";

        public const string READ_ALL = "Read.All";

        public const string WRITE_ALL = "Write.All";

        public const string TRUSTED_SERVICE = "TrustedService";
    }
}