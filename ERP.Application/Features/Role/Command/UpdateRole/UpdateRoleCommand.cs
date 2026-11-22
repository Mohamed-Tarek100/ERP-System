using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Command.UpdateRole
{
    public sealed record UpdateRoleCommand(string id,string? Name, IList<string>? Permissions) : IRequest<Result<Updated>>;
    
}
