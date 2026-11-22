using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Role.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Query.GetRoles
{
    public class GetRolesQueryHandler(IRoleService roleService) : IRequestHandler<GetRolesQuery, Result<List<RoleDto>>>
    {
        private readonly IRoleService _roleService = roleService;

        public async Task<Result<List<RoleDto>>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
        {
            return await _roleService.GetRoles(cancellationToken);
        }
    }
}
