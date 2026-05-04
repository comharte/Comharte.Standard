namespace Comharte.Service.Application.Handlers;

public interface INotificationValidator<in TNotification>
    where TNotification : INotification
{
    public Task Validate(TNotification notification);
}