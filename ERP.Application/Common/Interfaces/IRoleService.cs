using ERP.Application.Features.Role.Dto;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface IRoleService 
    {
        public Task<Result<List <RoleDto>>> GetRoles(CancellationToken cancellationToken, bool? includeDisabled = false);
        public Task<Result<RoleDto>> GetRoleDeatails(string id,CancellationToken cancellationToken);
        public Task<bool> IsRoleExistAsync(string Name,CancellationToken cancellationToken); 
        public bool IsPermissionValid(IList<string>Permissions,CancellationToken cancellationToken);

        public Task<Result<RoleDto>> AddRoleAsync(string Name,IList<string>Permissions, CancellationToken cancellationToken);


        public Task<Result<Updated>> UpdateRoleNameAsync(string id,string Name, CancellationToken cancellationToken);

        public Task<Result<Updated>> UpdateRolePermissionsAsync(string id,IList<string>Permissions,CancellationToken cancellationToken);

        public Task<Result<Deleted>> DeleteRoleAsync(string id,CancellationToken cancellationToken);


    }
}
