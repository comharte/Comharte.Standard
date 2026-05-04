namespace Comharte.Service.Hosting.Endpoints;

public class EndpointConfiguration
{
    private static readonly EndpointConfiguration _default = new();

    public static EndpointConfiguration DEFAULT => _default;

    public class AuthenticationConfiguration
    {
        public class BearerConfiguration
        {
            public string Authority { get; set; } = "";
            public string Audience { get; set; } = "";
        }

        public Dictionary<string, BearerConfiguration> Bearer { get; set; } = [];
    }

    public class CorsConfiguration
    {
        public bool IsEnabled { get; set; } = false;

        public List<string> AllowedOrigins { get; set; } = [];

        public List<string> AllowedMethods { get; set; } = [];

        public List<string> AllowedHeaders { get; set; } = [];

        public bool AllowCredentials { get; set; } = false;

        public List<string> ExposedHeaders { get; set; } = [];

        public int? PreflightMaxAge { get; set; }

        public bool AllowAnyOrigin => AllowedOrigins.Contains("*");

        public bool AllowAnyMethod => AllowedMethods.Contains("*");

        public bool AllowAnyHeader => AllowedHeaders.Contains("*");
    }

    public class MetadataConfiguration
    {
        public class ContactConfiguration
        {
            public string Name { get; set; } = "";

            public string Email { get; set; } = "";

            public string Url { get; set; } = "";
        }

        public class LicenseConfiguration
        {
            public string Name { get; set; } = "";

            public string Url { get; set; } = "";
        }

        public bool IsEnabled { get; set; } = false;

        public string Title { get; set; } = "API";

        public string Version { get; set; } = "v1";

        public string Description { get; set; } = "";

        public ContactConfiguration Contact { get; set; } = new();

        public LicenseConfiguration License { get; set; } = new();
    }

    public class SystemEndpointConfiguration
    {
        public bool HelloWorldEnabled { get; set; } = false;

        public bool PingEnabled { get; set; } = true;

        public bool HealthCheckEnabled { get; set; } = true;
    }

    public CorsConfiguration Cors { get; set; } = new();

    public MetadataConfiguration Metadata { get; set; } = new();

    public SystemEndpointConfiguration SystemEndpoints { get; set; } = new();

    public AuthenticationConfiguration Authentication { get; set; } = new();
}