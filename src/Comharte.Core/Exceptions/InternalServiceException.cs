namespace Comharte.Core.Exceptions;

public class InternalServiceException : Exception
{
    public const string GENERIC_MESSAGE = "An internal error occurred while processing the request.";

    public InternalServiceException(string message = GENERIC_MESSAGE)
        : base(message)
    { }
    public InternalServiceException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    public bool IsCritical { get; protected set; } = false;
}

public class InternalServiceCriticalException : InternalServiceException
{
    public InternalServiceCriticalException(string message)
        : base(message)
    {
        IsCritical = true;
    }
    public InternalServiceCriticalException(string message, Exception? innerException)
        : base(message, innerException)
    {
        IsCritical = true;
    }
}
