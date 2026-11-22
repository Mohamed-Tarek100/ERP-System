using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Role.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ERP.Application.Features.Role.Command.CreateRole
{
    public class CreateRoleCommandHandler (
        IRoleService roleService,
        ILogger<CreateRoleCommandHandler> logger) : IRequestHandler<CreateRoleCommand, Result<RoleDto>>
    {
        private readonly IRoleService _roleService = roleService;
        private readonly ILogger<CreateRoleCommandHandler> _logger = logger;

        public async Task<Result<RoleDto>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            var isRoleExist =await  _roleService.IsRoleExistAsync(request.Name, cancellationToken);

            if(isRoleExist)
            {
                _logger.LogWarning($"Role With Name {request.Name} is already Exist");
                return ApplicationErrors.DuplicatedRole;
            }

            var validPermissions = _roleService.IsPermissionValid(request.Permissions, cancellationToken);

            if(!validPermissions)
            {
                _logger.LogError("Permissions Are Invalid ");
                return ApplicationErrors.InvalidPermissions;
            }

            var response = await _roleService.AddRoleAsync(request.Name, request.Permissions, cancellationToken);

            if(!response.IsSuccess)
            {
                _logger.LogError("Create Role Go Error");
                return ApplicationErrors.CreateRoleFailed;
            }

            return response;

           
        }
    }
}
