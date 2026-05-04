namespace Comharte.Core.Exceptions;

public class InvalidRequestException : ServiceException
{
    public InvalidRequestException(string message, IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(message, messageParameters, innerException)
    { }

    public InvalidRequestException(string message, Exception? innerException = null)
        : this(message, null, innerException)
    { }
}