using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Role.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Query.GetRoleById
{
    public class GetRoleByIdQueryHandler(IRoleService roleService) : IRequestHandler<GetRoleByIdQuery, Result<RoleDto>>
    {
        private readonly IRoleService _roleService = roleService;

        public async Task<Result<RoleDto>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            return await _roleService.GetRoleDeatails(request.id,cancellationToken);
        }
    }
}
