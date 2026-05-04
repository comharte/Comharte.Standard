namespace Comharte.Core.Configuration;

internal class EnvironmentVariablesFromFileConfigurationSource : IConfigurationSource
{
    private readonly string _filePath;

    private readonly bool _ifFileExists;

    public EnvironmentVariablesFromFileConfigurationSource(string filePath, bool ifFileExists)
    {
        _filePath = filePath;
        _ifFileExists = ifFileExists;
    }

    public IConfigurationProvider Build(IConfigurationBuilder builder)
        => new EnvironmentVariablesFromFileConfigurationProvider(_filePath, _ifFileExists);
}

internal class EnvironmentVariablesFromFileConfigurationProvider : ConfigurationProvider
{
    private readonly string _filePath;

    private readonly bool _ifFileExists;

    public EnvironmentVariablesFromFileConfigurationProvider(string filePath, bool ifFileExists)
    {
        _filePath = filePath;
        _ifFileExists = ifFileExists;
    }

    public override void Load()
        => Load(_filePath);

    private void Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            if (_ifFileExists)
            {
                return;
            }

            throw new InternalServiceCriticalException($"Environment variables file {filePath} does not exists.");
        }

        var rawVariables = JsonSerializer.Deserialize<Dictionary<string, string?>>(File.ReadAllText(filePath))
            ?? throw new InternalServiceCriticalException("Could not deserialized environment variables from file");

        Data = rawVariables.ToDictionary(rw => rw.Key.Replace("__", ConfigurationPath.KeyDelimiter), rw => rw.Value);
    }
}

internal static class EnvironmentVariablesFromFileConfigurationSourceExtension
{

}