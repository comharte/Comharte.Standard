using static Comharte.Utils.Repository.Database.ConnectionStringBuilderConfiguration;

namespace Comharte.Utils.Repository.Database;

public class ConnectionStringBuilderConfiguration : Dictionary<string, ConnectionStringParameters>
{
    public class ConnectionStringParameters
    {
        public string Server { get; set; } = string.Empty;

        public string Database { get; set; } = string.Empty;
    }
}