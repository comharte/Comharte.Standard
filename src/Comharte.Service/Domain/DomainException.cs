namespace Comharte.Service.Domain;

public class DomainException : InvalidRequestException
{
    public DomainException(string message, IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(message, messageParameters, innerException)
    { }

    public DomainException(string message, Exception? innerException = null)
        : base(message, null, innerException)
    { }
}