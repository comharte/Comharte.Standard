namespace Comharte.Core.Http;

public class HttpExternalException
{
    public static HttpExternalException Create(Exception ex) => ex switch
    {
        AccessDeniedException ade => new HttpExternalException(HttpStatusCode.Forbidden, ade.Message, ade.MessageParameters),
        InvalidRequestException ire => new HttpExternalException(HttpStatusCode.BadRequest, ire.Message, ire.MessageParameters),
        NotFoundException nfe => new HttpExternalException(HttpStatusCode.NotFound, nfe.Message, nfe.MessageParameters),
        UnauthorizedAccessException uae => new HttpExternalException(HttpStatusCode.Unauthorized, uae.Message),
        UnauthorizedException ue => new HttpExternalException(HttpStatusCode.Unauthorized, ue.Message, ue.MessageParameters),
        ConfigurationException => new HttpExternalException(HttpStatusCode.InternalServerError),
        InternalServiceException => new HttpExternalException(HttpStatusCode.InternalServerError),
        _ => new HttpExternalException(HttpStatusCode.InternalServerError)
    };

    private const string DEFAULT_EXTERNAL_MESSAGE = "An error occurred while processing the http request.";

    private readonly int _statusCode;

    private readonly string _externalMessage;

    private readonly IReadOnlyDictionary<string, string> _parameters;

    private HttpExternalException(HttpStatusCode statusCode, string externalMessage = DEFAULT_EXTERNAL_MESSAGE, IReadOnlyDictionary<string, string>? parameters = null)
    {
        _statusCode = (int)statusCode;
        _externalMessage = externalMessage;
        _parameters = parameters ?? new Dictionary<string, string>();
    }

    public int StatusCode => _statusCode;

    public string ExternalMessage => _externalMessage;

    public IReadOnlyDictionary<string, string> ExternalParameters => _parameters;
}