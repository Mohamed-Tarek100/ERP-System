using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Notification.Command.MarkAsRead
{
    public sealed record MarkAsReadCommand(Guid NotificationId) : IRequest<Result<Unit>>;
    
}
