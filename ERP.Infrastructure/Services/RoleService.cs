using ERP.Abstractions.Constants;
using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Role.Dto;
using ERP.Domain.Features.Identity;
using ERP.Domain.Features.Result;
using ERP.Infrastructure.Data;
using ERP.Infrastructure.Errors;
using ERP.Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ERP.Infrastructure.Services
{
    public class RoleService (RoleManager<ApplicationRole>roleManager,AppDbContext context): IRoleService
    {
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly AppDbContext _context = context;

        public async Task<Result<RoleDto>> AddRoleAsync(string Name,IList<string>RequestPermissions,CancellationToken cancellationToken)
        {
            var role = new ApplicationRole()
            {

                Name = Name,
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };

            var result = await _roleManager.CreateAsync(role);

            if(result.Succeeded)
            {
                var permissions = RequestPermissions.Select(x => new IdentityRoleClaim<string>
                {
                    RoleId = role.Id,
                    ClaimType = Permissions.Type,
                    ClaimValue = x

                });

                await _context.AddRangeAsync(permissions);
                await _context.SaveChangesAsync(cancellationToken);

                var response= new RoleDto() { Id=role.Id,Name=Name,Permissions=RequestPermissions.ToList()};

                return response;
            }

            var error = result.Errors.First();

            return Error.Failure(error.Code, error.Description);
        }

        public async Task<Result<Deleted>> DeleteRoleAsync(string id, CancellationToken cancellationToken)
        {
            var findRole = await _roleManager.FindByIdAsync(id);

            if(findRole is  null)
            {
                return InfrastructureErrors.RoleNotFound;
            }

            findRole.IsDeleted = true;
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Deleted;


        }

        public async  Task<Result<RoleDto>> GetRoleDeatails( string id,CancellationToken cancellationToken)
        {
            var Role = await (from r in _roleManager.Roles
                       where r.Id == id &&!r.IsDeleted
                       join p in _context.RoleClaims
                       on r.Id equals p.RoleId into roleCalims
                       select new RoleDto
                       {
                           Id = r.Id,
                           Name = r.Name!,
                           Permissions = roleCalims.Select(x => x.ClaimValue).ToList()!

                       }).FirstOrDefaultAsync(cancellationToken);

            if(Role is null)
            {
                return InfrastructureErrors.RoleNotFound;
            }

            return Role;

        }

        public async  Task<Result<List<RoleDto>>> GetRoles(CancellationToken cancellationToken, bool? includeDisabled = false)
        {
            var roles = await (from r in _roleManager.Roles
                        where !r.IsDeleted ||
              (includeDisabled.HasValue && includeDisabled.Value)
                        join p in _context.RoleClaims 
                        on r.Id equals p.RoleId into rolesClaims
                         select new RoleDto
                        {
                           Id = r.Id,
                            Name = r.Name!,
                            Permissions = rolesClaims.Select(x=>x.ClaimValue).ToList()!
                        }) .ToListAsync(cancellationToken);

            return roles;
            
        }

        public  bool IsPermissionValid(IList<string> requestPermissions, CancellationToken cancellationToken)
        {
            var permissionsresult = Permissions.GetAllPermissions();

            var result = requestPermissions.Except(permissionsresult).Any();

            if (result)
            {
                return false;
            }

            return true;

        }

        public async Task<bool> IsRoleExistAsync(string Name, CancellationToken cancellationToken)
        {
            var result = await _roleManager.RoleExistsAsync(Name);

            return result;
        }

        public async  Task<Result<Updated>> UpdateRoleNameAsync(string id,string Name, CancellationToken cancellationToken)
        {
            var roleExists = await _roleManager.Roles.AnyAsync(x => x.Name == Name && x.Id != id);

            if (roleExists)
                return ApplicationErrors.DuplicatedRole;

            if (await _roleManager.FindByIdAsync(id) is not { } role)
                return InfrastructureErrors.RoleNotFound ;


            
            
                role.Name =Name;

                var result = await _roleManager.UpdateAsync(role);

                if (!result.Succeeded)
                {
                    var error = result.Errors.First();

                   return Error.Failure(error.Code, error.Description);
                }


            return Result.Updated;
            
        }

        public async  Task<Result<Updated>> UpdateRolePermissionsAsync(string id,IList<string>requestPermissions,CancellationToken cancellationToken)
        {
            if (await _roleManager.FindByIdAsync(id) is null)
                return InfrastructureErrors.RoleNotFound;
            var allowedPermissions = Permissions.GetAllPermissions();

            if (requestPermissions.Except(allowedPermissions).Any())
                return ApplicationErrors.InvalidPermissions;//.InvalidPermissions;


            var currentPermissions = await _context.RoleClaims
                .Where(x =>
                    x.RoleId == id &&
                    x.ClaimType == Permissions.Type)
                .Select(x => x.ClaimValue!)
                .ToListAsync(cancellationToken);


            var newPermissions = requestPermissions
                .Except(currentPermissions)
                .Select(x => new IdentityRoleClaim<string>
                {
                    ClaimType = Permissions.Type,
                    ClaimValue = x,
                    RoleId = id
                });


            var removedPermissions = currentPermissions
                .Except(requestPermissions);


            await _context.RoleClaims
                .Where(x =>
                    x.RoleId == id &&
                    x.ClaimType == Permissions.Type &&
                    removedPermissions.Contains(x.ClaimValue))
                .ExecuteDeleteAsync(cancellationToken);


            await _context.AddRangeAsync(newPermissions, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Updated;//0
        }
    }
}
