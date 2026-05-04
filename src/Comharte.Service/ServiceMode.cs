namespace Comharte.Service;

public class ServiceMode : Enumeration
{
    public static ServiceMode Find(string? key)
        => SingleOrDefault(key, UNKNOWN);

    public static ServiceMode UNKNOWN => _unkown;

    private static readonly ServiceMode _unkown = new(Guid.Parse("bd5936ed-ec9a-4341-9aa9-fc71639d0bd3"), nameof(UNKNOWN))
    {
        QueryEnabled = false,
        CommandEnabled = false,
        WorkerEnabled = false,
    };

    public static ServiceMode SERVER => _server;

    private static readonly ServiceMode _server = new(Guid.Parse("08b42c00-1219-4d29-80d6-16d23318db45"), nameof(SERVER))
    {
        QueryEnabled = true,
        CommandEnabled = true,
        WorkerEnabled = false,
    };

    public static ServiceMode SERVER_COMMAND => _serverCommand;

    private static readonly ServiceMode _serverCommand = new(Guid.Parse("14002c75-38a0-4e66-b77b-36631292b5eb"), nameof(SERVER_COMMAND))
    {
        CommandEnabled = true,
        QueryEnabled = false,
        WorkerEnabled = false,
    };

    public static ServiceMode SERVER_QUERY => _serverQuery;

    private static readonly ServiceMode _serverQuery = new(Guid.Parse("810ef501-c3ec-47d8-8c6d-f43356f884ce"), nameof(SERVER_QUERY))
    {
        QueryEnabled = true,
        CommandEnabled = false,
        WorkerEnabled = false,
    };

    public static ServiceMode WORKER => _worker;

    private static readonly ServiceMode _worker = new(Guid.Parse("976ac57e-9edb-4f01-93ed-a60f571a7d75"), nameof(WORKER))
    {
        WorkerEnabled = true,
        QueryEnabled = false,
        CommandEnabled = false,
    };

    public static ServiceMode HYBRID => _hybrid;

    private static readonly ServiceMode _hybrid = new(Guid.Parse("08f9ac91-9861-427d-814c-7ad2842f9cfa"), nameof(HYBRID))
    {
        WorkerEnabled = true,
        QueryEnabled = true,
        CommandEnabled = true,
    };

    private ServiceMode(Guid globalId, string key) : base(globalId, key)
    {
    }

    public bool QueryEnabled { get; private init; }

    public bool CommandEnabled { get; private init; }

    public bool WorkerEnabled { get; private set; }

    public bool ServerEnabled { get => QueryEnabled || CommandEnabled; }

    public bool Runnable { get => WorkerEnabled || ServerEnabled; }
}