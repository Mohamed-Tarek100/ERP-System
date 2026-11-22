using ERP.Application.Features.Role.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Query.GetRoleById
{
    public sealed record GetRoleByIdQuery(string id) : IRequest<Result<RoleDto>>;
    
}
