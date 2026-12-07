using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Notification.Dto
{
    public sealed record NotifictionDto(Guid Id,
    string Title,
    string Body,
    string Type,
    string? Data,
    bool IsRead,
    DateTimeOffset CreatedAtUtc);
    
}
