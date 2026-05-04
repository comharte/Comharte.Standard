namespace Comharte.Core.Security.Identities.Exceptions;

public class IdentityException : AccessDeniedException
{
    public IdentityException(string message, Exception? innerException = null)
        : base(message, innerException)
    { }
}