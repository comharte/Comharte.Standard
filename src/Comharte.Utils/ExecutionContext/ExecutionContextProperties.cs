namespace Comharte.Utils.ExecutionContext;

public class ExecutionContextProperties
{
    private readonly string _requestId;
    private readonly string _correlationId;
    private readonly string _transitType;

    private string? _sourceRequestId;
    private string? _requestType;
    private string? _requestHandler;
    private string? _identityRef;
    private string? _identityType;

    public ExecutionContextProperties(string requestId, string correlationId, string transitType)
    {
        _requestId = InitializeProperty(_requestHandler, requestId, nameof(RequestId));
        _correlationId = InitializeProperty(_correlationId, correlationId, nameof(CorrelationId));
        _transitType = InitializeProperty(_transitType, transitType, nameof(TransitType));
    }

    private static string InitializeProperty(string? currentValue, string? newValue, string propertyName)
    {
        if (!string.IsNullOrWhiteSpace(currentValue))
        {
            throw new InternalServiceCriticalException($"Property {propertyName} is already set");
        }

        if (string.IsNullOrWhiteSpace(newValue))
        {
            throw new InternalServiceException($"Cannot set empty value for property {propertyName}");
        }

        AddLoggerContext(propertyName, newValue);
        return newValue;
    }

    private static void AddLoggerContext(string property, string value)
        => LoggerContext.AddProperty(property, value);

    public string RequestId => _requestId;
    public string CorrelationId => _correlationId;
    public string TransitType => _transitType;

    public string? SourceRequestId { get => _sourceRequestId; set => _sourceRequestId = InitializeProperty(_sourceRequestId, value, nameof(SourceRequestId)); }
    public string? RequestType { get => _requestType; set => _requestType = InitializeProperty(_requestType, value, nameof(RequestType)); }
    public string? RequestHandler { get => _requestHandler; set => _requestHandler = InitializeProperty(_requestHandler, value, nameof(RequestHandler)); }

    public string? IdentityRef { get => _identityRef; set => _identityRef = InitializeProperty(_identityRef, value, nameof(IdentityRef)); }
    public string? IdentityType { get => _identityType; set => _identityType = InitializeProperty(_identityType, value, nameof(IdentityType)); }
}