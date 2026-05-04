namespace Comharte.Core.Exceptions;

public class ServiceException : Exception
{
    private readonly ImmutableDictionary<string, string> _messageParameters;

    public ServiceException(string message, IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(message, innerException)
    {
        _messageParameters = messageParameters?.ToImmutableDictionary() ?? [];
    }

    public ServiceException(string message, Exception? innerException = null)
        : this(message, null, innerException)
    { }

    public IReadOnlyDictionary<string, string> MessageParameters => _messageParameters;
}