using ERP.Application.Features.Notification.Dto;

namespace ERP.Api.Hub.Interfaces
{
    public interface INotificationClient
    {

        Task ReceiveNotification(NotifictionDto notification);
        Task UnreadCountChanged(int unreadCount);

    }
}
