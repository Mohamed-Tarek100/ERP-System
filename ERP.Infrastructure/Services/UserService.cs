using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Identity.Dtos;
using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Identity;
using ERP.Domain.Features.Result;
using ERP.Infrastructure.Data;
using ERP.Infrastructure.Errors;
using ERP.Infrastructure.Helpers;
using ERP.Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Services
{
    public class UserService(
        UserManager<AppUser> userManager,
        AppDbContext context,
        IHttpContextAccessor httpContextAccessor,
        IEmailNotification emailNotification,
        IRoleService roleService,
        RoleManager<ApplicationRole> roleManager,
        IEmailBodyBuilder emailBodyBuilder) : IUserSerivce  
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly AppDbContext _context = context;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IEmailNotification _emailNotification = emailNotification;
        private readonly IRoleService _roleService = roleService;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly IEmailBodyBuilder _emailBodyBuilder = emailBodyBuilder;

        public async Task<Result> AssignNewUserAsync(string FirstName, string LastName, string email, IList<string> Roles, CancellationToken cancellationToken)
        {
            var isEmailExist = await _userManager.Users.AnyAsync(x => x.Email == email,cancellationToken);

            if(isEmailExist)
            {
                return ApplicationErrors.DuplicatedEmail;
            }

            var user = new AppUser
            {
                Email = email,
                FirstName = FirstName,
                LastName = LastName,
                UserName = email
            };

            

            var allowedRoles = _roleManager.Roles.Select(x => x.Name); 
            if(Roles.Except(allowedRoles).Any())
            {
                return InfrastructureErrors.InvalidRoles;
            }
            var result = await _userManager.CreateAsync(user);


            if (!result.Succeeded)
            {
                var error = result.Errors.First();

                return Error.Failure(error.Code, error.Description);

            }

            await _userManager.AddToRolesAsync(user, Roles);

            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            code=WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            await EmailConfirmation(user, code);

            return Result.Success;
        }

        public async Task<Result>SetupAccountUser(string email,string password,string code,CancellationToken cancellationToken)
        {
            var user = await  _userManager.FindByEmailAsync(email);
            if(user is  null)
            {
                return ApplicationErrors.UserNotFound;
            }

            if(user.EmailConfirmed)
            {
                return InfrastructureErrors.DuplicatedConfirmationEmail;
            }

            string decodedCode;
            try
            {
                decodedCode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch
            {
                return Error.Validation("Code.Invalid", "Invalid confirmation code");
            }


            var confirmResult = await _userManager.ConfirmEmailAsync(user, decodedCode);

            if(!confirmResult.Succeeded)
            {
                return InfrastructureErrors.InvalidCode;
            }

            var addPasswordresult = await _userManager.AddPasswordAsync(user, password);

            if(!addPasswordresult.Succeeded)
            {
                var error = addPasswordresult.Errors.First();
                return Error.Failure(error.Code, error.Description);
            }

            return Result.Success;

        }

        public async Task EmailConfirmation(AppUser user, string code)
        {
            var origin = _httpContextAccessor.HttpContext?.Request.Headers.Origin;
            var emailBody = _emailBodyBuilder.GenerateEmailBody("EmailConfirmation",

                new Dictionary<string, string>
                {
                    {"{{name}}",user.FirstName },
                    {"{{action_url}}",$"{origin}/auth/emailConformation?userId={user.Id}&code={code}" }
                }

                );

            await _emailNotification.EmailNotificationAsync(user.Email!, "🔗ERP System : Email Confirmation", emailBody);
        }

        public async Task<Result> ChangePasswordAsync(string UserId,string oldPassword, string newPassword, CancellationToken cancellationToken)
        {
            var user=await _userManager.FindByIdAsync(UserId);

            var result =await _userManager.ChangePasswordAsync(user!, oldPassword, newPassword);

            if (result.Succeeded) return Result.Success;

            var error = result.Errors.First();
            return Error.Validation(error.Code, error.Description);
           
        }

        public async Task<Result<UserDto>> GetUserAsync(string UserId, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if(user is null)
            {
                return ApplicationErrors.UserNotFound;
            }
            var roles = await _userManager.GetRolesAsync(user!);

            return new UserDto(user.Id, user.FirstName, user.LastName, user.Email!, roles);

        }

        public async Task<Result<PaginatedList<UserDto>>> GetUsers(int PageNumber, int PageSize, CancellationToken cancellationToken)
        {
            var query = (from u in _context.Users
                         join ur in _context.UserRoles on u.Id equals ur.UserId
                         join r in _context.Roles on ur.RoleId equals r.Id into roles
                         select new 
                         { 
                                               u.Id,
                                               u.FirstName,
                                               u.LastName,
                                             email=  u.Email!,
                                          Roles=     roles.Select(x => x.Name).ToList()!
                         }
                         ).GroupBy(x=>new {x.Id,x.FirstName,x.LastName,x.email})
                         .Select(x=> new UserDto 
                         (
                             x.Key.Id,
                             x.Key.FirstName,
                             x.Key.LastName,
                             x.Key.email,
                             x.SelectMany(z=>z.Roles)  
                         )) 
                         .AsQueryable(); 

            var count = await query.CountAsync(cancellationToken);

            var users = await query.AsNoTracking().Skip((PageNumber - 1) * PageSize).Take(PageSize).ToListAsync(cancellationToken);

            return new PaginatedList<UserDto>
            {
                PageNumber = PageNumber,
                PageSize = PageSize,
                TotalPages = (int)Math.Ceiling(count / (double)PageSize),
                TotalCount = count,
                Items= users
            };


        }


        public async Task<Result<Updated>> UpdatedUserAsync(string id,string? FirstName, string? LastName, IList<string>? Roles,CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(id);

            if(user is null)
            {
                return ApplicationErrors.UserNotFound;
            }




            if(!string.IsNullOrEmpty(FirstName))
            {
                user.FirstName = FirstName;
            }
            if(!string.IsNullOrEmpty(LastName))
            {
                user.LastName = LastName;
            }


            if (Roles is not null)
            {
                var allowedRoles = await _roleService.GetRoles(
                    cancellationToken: cancellationToken);

                if (Roles.Except(allowedRoles.Value.Select(x => x.Name)).Any())
                    return InfrastructureErrors.InvalidRoles;

                await _context.UserRoles
                    .Where(x => x.UserId == id)
                    .ExecuteDeleteAsync(cancellationToken);

                var roleResult = await _userManager.AddToRolesAsync(user, Roles);

                if (!roleResult.Succeeded)
                {
                    var error = roleResult.Errors.First();

                    return Error.Failure(error.Code, error.Description);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Updated;
        }


    }
}
