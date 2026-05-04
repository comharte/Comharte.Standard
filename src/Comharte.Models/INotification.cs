namespace Comharte.Models;

public interface INotification : IRequest<NotificationResult>;

public class NotificationResult : IRequestResult
{
    public static implicit operator Task<NotificationResult>(NotificationResult _) => SuccessTask;

    public static readonly Task<NotificationResult> SuccessTask = Task.FromResult(new NotificationResult());

    public static readonly NotificationResult Success = new();
}