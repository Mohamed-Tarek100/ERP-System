using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Notification.Query.GetUnReadCountNotification
{
    public sealed record GetUnReadCountNotificationQuery : IRequest<Result<int>>;
    
}
