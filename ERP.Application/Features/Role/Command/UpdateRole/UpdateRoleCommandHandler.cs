using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Command.UpdateRole
{
    public class UpdateRoleCommandHandler(IRoleService roleService,ILogger<UpdateRoleCommandHandler>logger) : IRequestHandler<UpdateRoleCommand, Result<Updated>>
    {
        private readonly IRoleService _roleService = roleService;
        private readonly ILogger<UpdateRoleCommandHandler> _logger = logger;

        public async Task<Result<Updated>> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            if (request.Name is null && request.Permissions is null)
            {
                return ApplicationErrors.NoThingToUpdate;
            }

            if (request.Name is not null)
            {
              var resultName= await  _roleService.UpdateRoleNameAsync(request.id, request.Name, cancellationToken);

                if(!resultName.IsSuccess)
                {
                    _logger.LogError("Update Role Name Go Wrong and failed ");
                    return resultName;
                }
            }

            if(request.Permissions is not null )
            {
                if(request.Permissions.Count==0)
                {
                    _logger.LogError("Permissions Can not be empty");
                    return ApplicationErrors.PermissionFieldEmpty;
                }

               var resultPermissions=await  _roleService.UpdateRolePermissionsAsync(request.id, request.Permissions, cancellationToken);

                if( !resultPermissions.IsSuccess )
                {
                    _logger.LogError("Update Role Permissions Failed");

                    return resultPermissions;
                }
            }

            return Result.Updated;
        }
    }
}
