using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Notification.Dto;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Notification.Query.GetNotificationsQuery
{
    public sealed record GetNotificationQuery(int Page, int PageSize,bool UnReadOnly=false) : ICachedQuery<Result<PaginatedList<NotifictionDto>>>
    {
        public string CacheKey => $"notification:p={Page}:ps={PageSize}" +
        $":q={UnReadOnly}";

        public string[] Tags => ["notification"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
