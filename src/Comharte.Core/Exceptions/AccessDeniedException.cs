namespace Comharte.Core.Exceptions;

public class AccessDeniedException : ServiceException
{
    private const string MESSAGE_FORMAT = "{0}_ACCESS_DENIED";

    private const string RESOURCE_IDENTIFIER_PARAMETER_NAME = "Identifier";

    public static string FormatMessage(string resource)
        => string.Format(MESSAGE_FORMAT, resource.ToUpperInvariant());

    public AccessDeniedException(string resource, Exception? innerException = null)
        : base(FormatMessage(resource), innerException)
    { }
    public AccessDeniedException(string resource, object identifier, Exception? innerException = null)
        : base(FormatMessage(resource), new Dictionary<string, string> { { RESOURCE_IDENTIFIER_PARAMETER_NAME, identifier.ToString() ?? string.Empty } }, innerException)
    { }

    public AccessDeniedException(string resource, IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(FormatMessage(resource), messageParameters, innerException)
    { }
}

public class AccessDeniedException<TResource> : AccessDeniedException
{
    public AccessDeniedException(Exception? innerException = null)
        : base(typeof(TResource).Name, innerException)
    { }

    public AccessDeniedException(IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(typeof(TResource).Name, messageParameters, innerException)
    { }

    public AccessDeniedException(string resource, object identifier, Exception? innerException = null) 
        : base(resource, identifier, innerException)
    { }
}