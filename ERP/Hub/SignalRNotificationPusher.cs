using ERP.Api.Hub.Interfaces;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Notification.Dto;
using Microsoft.AspNetCore.SignalR;

namespace ERP.Api.Hub
{
    public class SignalRNotificationPusher(IHubContext<NotificationHub,INotificationClient> hub) : INotificationPusherRealTime
    {
        private readonly IHubContext<NotificationHub, INotificationClient> _hub = hub;

        public Task PushAsync(string userId, NotifictionDto notification, CancellationToken ct = default)
        => _hub.Clients.User(userId).ReceiveNotification(notification);


        public Task PushUnreadCountAsync(string userId, int unreadCount, CancellationToken ct = default)
        => _hub.Clients.User(userId).UnreadCountChanged(unreadCount);
    }
}
