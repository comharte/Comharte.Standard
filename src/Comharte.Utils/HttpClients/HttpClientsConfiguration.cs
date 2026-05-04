using static Comharte.Utils.HttpClients.HttpClientsConfiguration;

namespace Comharte.Utils.HttpClients;

internal class HttpClientsConfiguration : Dictionary<string, HttpClientConfiguration>
{
    private static readonly HttpClientsConfiguration _default = [];

    public static HttpClientsConfiguration DEFAULT => _default;

    public class CustomResilience
    {
        public int Timeout { get; set; }

        public int MaxRetryAttempts { get; set; }

        public int RetryDelay { get; set; }

        public bool UseJitter { get; set; }

        public bool CircuitBreaker { get; set; }
    }

    public class HttpClientConfiguration
    {
        public string BaseAddress { get; set; } = string.Empty;

        public string Scope { get; set; } = string.Empty;

        public string? Authorization { get; set; }

        public string Route { get; set; } = string.Empty;

        public bool? ByPassServerCertificatValidation { get; set; }

        public int? Timeout { get; set; }

        public CustomResilience? CustomResilience { get; set; }
    }
}