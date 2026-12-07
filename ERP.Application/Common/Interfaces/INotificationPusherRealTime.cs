using ERP.Application.Features.Notification.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface INotificationPusherRealTime
    {
        Task PushAsync(string userId, NotifictionDto notification, CancellationToken ct = default);
        Task PushUnreadCountAsync(string userId, int unreadCount, CancellationToken ct = default);
    }
}
