using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Notification.Command.MarkAllAsRead
{
    public sealed record MarkAllAsReadCommand() : IRequest<Result<Unit>>;
    
}
