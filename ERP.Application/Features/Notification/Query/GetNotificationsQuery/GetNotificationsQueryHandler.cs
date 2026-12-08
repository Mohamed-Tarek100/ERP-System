using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Notification.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ERP.Application.Features.Notification.Query.GetNotificationsQuery
{
    public class GetNotificationsQueryHandler(IAppDbContext context,IUser user) : IRequestHandler<GetNotificationQuery, Result<PaginatedList<NotifictionDto>>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IUser _user = user;

        public async Task<Result<PaginatedList<NotifictionDto>>> Handle(GetNotificationQuery request, CancellationToken cancellationToken)
        {
            var userId = _user.Id;

            var notifications= _context.Notification.AsNoTracking().Where(x=>x.UserId== userId);

            if(request.UnReadOnly)
            {
                notifications = notifications.Where(x => !x.IsRead);
            }

            var count=await notifications.CountAsync(cancellationToken);

            var items= await notifications.OrderByDescending(X=>X.CreatedAtUtc)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new NotifictionDto(x.Id, x.Title, x.Body, x.Type, x.Data, x.IsRead, x.CreatedAtUtc))
                .ToListAsync(cancellationToken);


            var result = new PaginatedList<NotifictionDto>
            {
                Items = items,
                PageNumber = request.Page,
                PageSize = request.PageSize,
                TotalCount = count,
                TotalPages = (int)Math.Ceiling(count / (double)request.PageSize)
            };


            return result;



        }
    }
}
