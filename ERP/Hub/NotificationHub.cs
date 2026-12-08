using ERP.Api.Hub.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ERP.Api.Hub
{

    [Authorize]
    public class NotificationHub(ILogger<NotificationHub>logger):Hub<INotificationClient>
    {
        private readonly ILogger<NotificationHub> _logger = logger;

        public override Task OnConnectedAsync()
        {
            _logger.LogDebug("User {UserId} connected ({ConnectionId})", Context.UserIdentifier, Context.ConnectionId);

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogDebug("User {UserId} disconnected ({ConnectionId})", Context.UserIdentifier, Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }
    }
}
