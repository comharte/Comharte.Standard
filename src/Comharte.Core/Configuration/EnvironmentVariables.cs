namespace Comharte.Core.Configuration;

public class EnvironmentVariables
{
    private readonly string[] _args;

    public EnvironmentVariables(string[] args)
    {
        _args = args;
    }

    public string[] Args => _args;

    public bool TryGetVariable(string[] names, [MaybeNullWhen(false)] out string value)
    {
        value = null;

        foreach (var name in names)
        {
            var envVariable = Environment.GetEnvironmentVariable(name);

            if (envVariable != null)
            {
                value = envVariable;
                return true;
            }

            var argName = $"--{name}=";

            var argVariables = _args.Where(arg => arg.StartsWith(argName));

            if (argVariables.Any())
            {
                var argVariableValues = argVariables.Select(arg => arg.Substring(argName.Length));
                value = string.Join(';', argVariableValues);
                return true;
            }
        }

        return false;
    }

    public string GetVariable(string[] names)
        => TryGetVariable(names, out var value)
            ? value
            : throw new ArgumentException($"Environmental parameter not found: {string.Join(',', names)}");
}