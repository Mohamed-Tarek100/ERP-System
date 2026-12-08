using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Notification.Query.GetUnReadCountNotification
{
    public class GetUnReadCountNotificationsQueryHandler(IAppDbContext context,IUser user) : IRequestHandler<GetUnReadCountNotificationQuery, Result<int>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IUser _user = user;

        public async Task<Result<int>> Handle(GetUnReadCountNotificationQuery request, CancellationToken cancellationToken)
        {
            var userId = _user.Id;

            if(string.IsNullOrWhiteSpace(userId))
            {
                return ApplicationErrors.UserNotAuhtorized;
            }

            var count = await _context.Notification.AsNoTracking().CountAsync(x => x.UserId == userId && !x.IsRead,cancellationToken);//.CountAsync(cancellationToken);

            return count;

        }
    }
}
