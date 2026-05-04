namespace Comharte.Service.Application.Handlers;

public interface INotificationHandler<in TNotification>
    where TNotification : INotification
{
    public Task Handle(TNotification notification);
}
