using ERP.Application.Features.Role.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Query.GetRoles
{
    public sealed record GetRolesQuery() : IRequest<Result<List<RoleDto>>>;
   
}
