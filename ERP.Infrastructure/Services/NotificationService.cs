using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Notification.Dto;
using ERP.Domain.Features.Notification;
using ERP.Domain.Features.Result;
using ERP.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ERP.Infrastructure.Services
{
    public class NotificationService(IAppDbContext context,INotificationPusherRealTime pusherRealTime,ILogger<NotificationService>logger,IIdentityService identityService,HybridCache cache) : INotificationService
    {

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);// for serialize data object
        private readonly IAppDbContext _context = context;
        private readonly INotificationPusherRealTime _pusherRealTime = pusherRealTime;
        private readonly ILogger<NotificationService> _logger = logger;
        private readonly IIdentityService _identityService = identityService;
        private readonly HybridCache _cache = cache;

        
        public Task<Result> SendAsync(string userId, string title, string body, string type, object? data = null, CancellationToken ct = default)
        => SendToUsersAsync([userId], title, body, type, data, ct);

        public async Task<Result> SendToRoleAsync(string role, string title, string body, string type, object? data = null, CancellationToken ct = default)
        {
            var userIds = await _identityService.GetUserIdsInRoleAsync(role, ct);
            await SendToUsersAsync(userIds, title, body, type, data, ct);

            return Result.Success;
        }

       // 1 => save notification in data base
       // 2 => Push notification into hub to be real time with signal r

        public async Task<Result> SendToUsersAsync(IReadOnlyCollection<string> userIds, string title, string body, string type,
       object? data = null, CancellationToken ct = default)
        {
            var targets = userIds.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            if (targets.Count == 0) return Error.Validation("Users.NotFound", "Users Not Found in data base !");

            var json = data is null ? null : JsonSerializer.Serialize(data, JsonOptions);

            var notifications = new List<Notification>();

            foreach (var userId in targets)
            {
                var result = Notification.Create(
                    Guid.NewGuid(),
                    userId,
                    title,
                    body,
                    type,
                    json);

                if (result.IsError)
                    return result.Errors;

                notifications.Add(result.Value);
            }


            await _context.Notification.AddRangeAsync(notifications, ct);
            await _context.SaveChangesAsync(ct);

            await _cache.RemoveByTagAsync("notification", ct);

            
            foreach (var n in notifications)
            {
                try
                {
                    var unreadCounts = await context.Notification
                                                    .AsNoTracking()
                                                    .Where(x => targets.Contains(x.UserId) && !x.IsRead)
                                                    .GroupBy(x => x.UserId)
                                                    .Select(g => new { UserId = g.Key, Count = g.Count() })
                                                    .ToDictionaryAsync(x => x.UserId, x => x.Count, ct);
                    var dto = new NotifictionDto(n.Id, n.Title, n.Body, n.Type, n.Data, n.IsRead, n.CreatedAtUtc);
                    await _pusherRealTime.PushAsync(n.UserId, dto, ct);
                    await _pusherRealTime.PushUnreadCountAsync(n.UserId, unreadCounts.GetValueOrDefault(n.UserId));
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to push notification {NotificationId} to user {UserId}", n.Id, n.UserId);
                }
            }

            return Result.Success;
        }
    }
}
