using ERP.Application.Features.Role.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Command.CreateRole
{
    public sealed record CreateRoleCommand(string Name, IList<string> Permissions):IRequest<Result<RoleDto>>;
    
}
