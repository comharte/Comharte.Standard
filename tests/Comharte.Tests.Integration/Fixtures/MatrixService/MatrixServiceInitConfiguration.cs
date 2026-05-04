namespace Comharte.Tests.Integration.Fixtures.MatrixService;

internal class MatrixServiceInitConfiguration : EnvironmentVariablesFromFileConfigurationSource
{
    private static readonly string ENVIRONMENT_VARIABLES_FILE = $"Fixtures{Path.DirectorySeparatorChar}MatrixService{Path.DirectorySeparatorChar}settings.local.json";

    public MatrixServiceInitConfiguration()
        : base(ENVIRONMENT_VARIABLES_FILE, true)
    {
    }
}