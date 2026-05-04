namespace Comharte.Tests.Integration.Fixtures;

public class TestArgs : IReadOnlyCollection<string>
{
    public static implicit operator string[](TestArgs args) => [.. args._args];

    private const string CONTENT_ROOT_ARG_PREFIX = "--contentRoot=";

    public const string DEFAULT_TEST_DIRECTORY_NAME = "tests";

    private readonly List<string> _args = [];

    public TestArgs(string[] args, string testDirectoryName = DEFAULT_TEST_DIRECTORY_NAME)
    {
        foreach (var arg in args)
        {
            //--contentRoot=D:\Comharte\Repositories\Comharte.Standard.v2\Comharte.Tests.Integration
            if (arg.StartsWith(CONTENT_ROOT_ARG_PREFIX))
            {
                var directories = arg.Split(Path.DirectorySeparatorChar).ToList();
                directories.Insert(directories.Count - 1, testDirectoryName);
                _args.AddRange(string.Join(Path.DirectorySeparatorChar, directories));
                continue;
            }

            _args.Add(arg);
        }
    }

    public int Count => _args.Count;

    public IEnumerator<string> GetEnumerator()
        => _args.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();
}