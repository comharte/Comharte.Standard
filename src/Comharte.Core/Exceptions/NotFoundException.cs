namespace Comharte.Core.Exceptions;

public class NotFoundException : ServiceException
{
    private const string MESSAGE_FORMAT = "{0}_NOT_FOUND";

    private const string RESOURCE_IDENTIFIER_PARAMETER_NAME = "Identifier";

    public static string FormatMessage(string resource)
        => string.Format(MESSAGE_FORMAT, resource.ToUpperInvariant());

    public NotFoundException(string resource, Exception? innerException = null)
        : base(FormatMessage(resource), innerException)
    { }

    public NotFoundException(string resource, object identifier, Exception? innerException = null)
        : base(FormatMessage(resource), new Dictionary<string, string> { { RESOURCE_IDENTIFIER_PARAMETER_NAME, identifier.ToString() ?? string.Empty } }, innerException)
    { }

    public NotFoundException(string resource, IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(FormatMessage(resource), messageParameters, innerException)
    { }
}

public class NotFoundException<TResource> : NotFoundException
{
    public NotFoundException(Exception? innerException = null)
        : base(typeof(TResource).Name, innerException)
    {
    }

    public NotFoundException(IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(typeof(TResource).Name, messageParameters, innerException)
    { }

    public NotFoundException(string resource, object identifier, Exception? innerException = null)
        : base(resource, identifier, innerException)
    { }
}