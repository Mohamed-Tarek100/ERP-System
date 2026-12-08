using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Notification.Command.MarkAsRead
{
    public class MarkAsReadCommandHandler(IAppDbContext context,IUser user,INotificationPusherRealTime notificationPusherRealTime,HybridCache cache) : IRequestHandler<MarkAsReadCommand, Result<Unit>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IUser _user = user;
        private readonly INotificationPusherRealTime _notificationPusherRealTime = notificationPusherRealTime;
        private readonly HybridCache _cache = cache;

        public async Task<Result<Unit>> Handle(MarkAsReadCommand request, CancellationToken cancellationToken)
        {

            var userId = _user.Id;

            if(string.IsNullOrWhiteSpace(userId))
            {
                return ApplicationErrors.UserNotAuhtorized;
            }


            var notification = await _context.Notification.FirstOrDefaultAsync(x => x.Id == request.NotificationId&&x.UserId==userId, cancellationToken);

            if(notification is null)
            {
                return ApplicationErrors.NotificationNotFound;
            }


            notification.MarkAsRead();
            await context.SaveChangesAsync(cancellationToken);

            await _cache.RemoveByTagAsync("notification", cancellationToken);

            var unread=await _context.Notification.AsNoTracking().CountAsync(x=>x.UserId==userId&&!x.IsRead,cancellationToken);

            await _notificationPusherRealTime.PushUnreadCountAsync(userId,unread,cancellationToken);

            return Unit.Value;


        }
    }
}
