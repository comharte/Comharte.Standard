namespace Comharte.Core.Exceptions;

public class UnauthorizedException : ServiceException
{
    public const string MESSAGE = "UNAUTHORIZED";

    private const string HINTS_PARAMETER_NAME = "Hints";


    public UnauthorizedException(List<string> hints, Exception? innerException = null)
        : base(MESSAGE, new Dictionary<string, string> { { HINTS_PARAMETER_NAME, string.Join(", ", hints) } }, innerException)
    { }
    public UnauthorizedException(Exception? innerException = null)
        : this(new List<string>(), innerException)
    { }

    public UnauthorizedException(string hint, Exception? innerException = null)
        : this([hint], innerException)
    { }
}