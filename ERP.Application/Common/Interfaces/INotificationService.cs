using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface INotificationService
    {

        Task<Result> SendAsync(string userId, string title, string body, string type,object? data = null, CancellationToken ct = default);

        Task<Result> SendToUsersAsync(IReadOnlyCollection<string> userIds, string title, string body, string type,object? data = null, CancellationToken ct = default);

        Task<Result> SendToRoleAsync(string role, string title, string body, string type,object? data = null, CancellationToken ct = default);

    }
}
