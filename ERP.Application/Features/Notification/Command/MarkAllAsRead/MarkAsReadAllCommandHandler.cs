using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Notification.Command.MarkAllAsRead
{
    public class MarkAsReadAllCommandHandler(IUser user,IAppDbContext context,INotificationPusherRealTime notificationPusherRealTime,HybridCache cache) : IRequestHandler<MarkAllAsReadCommand, Result<Unit>>
    {
        private readonly IUser _user = user;
        private readonly IAppDbContext _context = context;
        private readonly INotificationPusherRealTime _notificationPusherRealTime = notificationPusherRealTime;
        private readonly HybridCache _cache = cache;

        public async Task<Result<Unit>> Handle(MarkAllAsReadCommand request, CancellationToken cancellationToken)
        {
            var userId=_user.Id;

            if(string.IsNullOrWhiteSpace(userId))
            {
                return ApplicationErrors.UserNotAuhtorized;
            }


            var now = DateTime.UtcNow;

            
            await _context.Notification
                .Where(x => x.UserId == userId && !x.IsRead)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.IsRead, true)
                    .SetProperty(x => x.ReadAtUtc, now), cancellationToken);

            await _cache.RemoveByTagAsync("notification", cancellationToken);

            await _notificationPusherRealTime.PushUnreadCountAsync(userId, 0, cancellationToken);

            return Unit.Value;



        }
    }
}
