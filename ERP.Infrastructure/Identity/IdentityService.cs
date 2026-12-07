using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Identity;
using ERP.Application.Features.Identity.Dtos;
using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Identity;
using ERP.Domain.Features.Result;
using ERP.Infrastructure.BackgroundJobs;
using ERP.Infrastructure.Data;
using ERP.Infrastructure.Errors;
using ERP.Infrastructure.Helpers;
using ERP.Infrastructure.Identity.Constants;
using ERP.Infrastructure.Identity.Models;
using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Identity
{ 
    public class IdentityService(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        IUserClaimsPrincipalFactory<AppUser> claimsPrincipalFactory,
        IAuthorizationService authorizationService,
        IEmailNotification emailNotification,
        IHttpContextAccessor httpContextAccessor,
        IPermissionService permissionService,
        IEmailBodyBuilder emailBodyBuilder,
        IBackgroundJobClient jobClient,
        RoleManager<ApplicationRole> roleManager,
        AppDbContext context ) : IIdentityService
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly SignInManager<AppUser> _signInManager = signInManager;
        private readonly IUserClaimsPrincipalFactory<AppUser> _claimsPrincipalFactory = claimsPrincipalFactory;
        private readonly IAuthorizationService _authorizationService = authorizationService;
        private readonly IEmailNotification _emailNotification = emailNotification;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IPermissionService _permissionService = permissionService;
        private readonly IEmailBodyBuilder _emailBodyBuilder = emailBodyBuilder;
       
        private readonly IBackgroundJobClient _jobClient = jobClient;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly AppDbContext _context = context;

        public async Task<Result<AppUserDto>> AuthenticateAsync(string email, string Password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return Error.NotFound("User_Not_Found", $"User with email {UtilityService.MaskEmail(email)} not found");
            }

            if (!user.EmailConfirmed)
            {
                return Error.Conflict("Email_Not_Confirmed", $"email '{UtilityService.MaskEmail(email)}' not confirmed");
            }

            //var checkpassword = await _userManager.CheckPasswordAsync(user, Password);
            //if (!checkpassword)
            //{
            //    return Error.Conflict("Invalid_Login_Attempt", "Email / Password are incorrect");
            //}

            var checkPassword = await _signInManager.PasswordSignInAsync(email, Password ,false, true);
            if (checkPassword.IsLockedOut)
            {
                return InfrastructureErrors.LockoutUser;
            }
            if (!checkPassword.Succeeded)
            {
                return Error.Conflict("Invalid_Login_Attempt", "Email / Password are incorrect");
            }

            return new AppUserDto(user.Id, user.Email!,user.FirstName,user.LastName, await _userManager.GetRolesAsync(user), await _userManager.GetClaimsAsync(user));
        }

        public async Task<bool> AuthrizeAsync(string UserId, string PolicyName)
        {
            var user =await  _userManager.FindByIdAsync(UserId);
            if(user is null)
            {
                return false;
            }

            var principal = await _claimsPrincipalFactory.CreateAsync(user);

            var result = await _authorizationService.AuthorizeAsync(principal, PolicyName!);

            return result.Succeeded;
        }

        public async Task<Result<bool>> ConfirmEmail(string UserId, string Code)
        {
            var user=await  _userManager.FindByIdAsync(UserId);
            if(user is null)
            {
                return ApplicationErrors.UserNotFound;
            }
            string ? decodedCode;
            try
            {
                 decodedCode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(Code));

            }catch(FormatException)
            {
                return InfrastructureErrors.InvalidCode;
            }

            var result = await _userManager.ConfirmEmailAsync(user, decodedCode);
            if(result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, DefaultRole.Member);
                return true;
            }

            var error = result.Errors.First();

            return Error.Failure(error.Code, error.Description);

        }

        public async Task<Result<AppUserDto>> GetUserByIdAsync(string UserId,CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(UserId) ?? throw new InvalidOperationException(nameof(UserId)); ;
           

            var roles= await _userManager.GetRolesAsync(user);

            var calims = await _userManager.GetClaimsAsync(user);


            return new AppUserDto(user.Id,user.Email!, user.FirstName, user.LastName, roles,calims);

        }

        public async Task<string?> GetUserNameAsync(string UserId)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            return user?.UserName;
        }

       

        public async  Task<bool> IsInRoleAsync(string UserId, string Role)
        {
            var user = await _userManager.FindByIdAsync(UserId);

            return user != null && await _userManager.IsInRoleAsync(user, Role);
        }

        public async Task<Result<bool>> Register(string email, string Password,string FirstName,string LastName)
        {
            var isEmailExist= await _userManager.Users.AnyAsync(x=>x.Email==email);
            if(isEmailExist)
            {
                return Error.Conflict("Register Conflict", "Regsiter Conflicted Because Duplicated Email");
            }

            var user = new AppUser
            {
                Email = email,
                FirstName = FirstName,
                LastName = LastName
               ,
                UserName = email
            };

            

            var result = await _userManager.CreateAsync(user, Password);

            if(!result.Succeeded)
            {
                var error = result.Errors.First();

                return Error.Failure(error.Code, error.Description);
                
            }
            // generate verfication code to confirm email 
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            var job = Job.FromExpression<IdentityService>(x => x.EmailConfirmation(user, code));

            _jobClient.Create(
                job,
                new EnqueuedState(HangfireQueues.Emails));
            //await EmailConfirmation(user, code);

            return true;

        }

        public async  Task<Result<bool>> ResendConfirmEmail(string Email)
        {
            var user = await _userManager.FindByEmailAsync(Email);
            if (user is null)
            {
                return ApplicationErrors.UserNotFound;
            }

            if(user.EmailConfirmed)
            {
                return InfrastructureErrors.DuplicatedConfirmationEmail;
            }

            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            var job = Job.FromExpression<IdentityService>(x => x.EmailConfirmation(user, code));

            _jobClient.Create(
                job,
                new EnqueuedState(HangfireQueues.Emails));

            //await EmailConfirmation(user, code);
            return true;
        }

        public async Task<Result> ResetPasswordAsync(string Email, string code, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(Email);

            if(user is null)
            {
                // misleading
                return InfrastructureErrors.InvalidCode;
            }

            IdentityResult result;

            try
            {
               var decodedcode= Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
                result=await _userManager.ResetPasswordAsync(user,decodedcode,newPassword);

            }catch(FormatException)
            {
                result = IdentityResult.Failed(_userManager.ErrorDescriber.InvalidToken());
            }

            if(result.Succeeded)
            {
                return Result.Success;
            }

            var error = result.Errors.First();

            return Error.Failure(error.Code, error.Description);

            
        }

        public async Task<Result> SendResentPasswordCodeAsync(string Email)
        {
            var user =await  _userManager.FindByEmailAsync(Email);
            if(user is null)
            {
                return Result.Success;
            }
            if(!user.EmailConfirmed)
            {
                return InfrastructureErrors.EmailNotConfimrd;
            }
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);

            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            var job = Job.FromExpression<IdentityService>(x => x.SendResetEmailAsync(user, code));

            _jobClient.Create(
                job,
                new EnqueuedState(HangfireQueues.Emails));

           // await SendResetEmailAsync(user, code)   ;

            return Result.Success;

        }

        public async Task EmailConfirmation(AppUser user,string code)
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
        private async Task SendResetEmailAsync(AppUser user,string code)
        {
            var origin = _httpContextAccessor.HttpContext?.Request.Headers.Origin;
            var emailBody = _emailBodyBuilder.GenerateEmailBody("ForgetPassword",

                new Dictionary<string, string>
                {
                    {"{{name}}",user.FirstName },
                    {"{{action_url}}",$"{origin}/auth/forgetpassword?email={user.Email}&code={code}" }
                }

                );

            await _emailNotification.EmailNotificationAsync(user.Email!, "🔗ERP System : Change Password", emailBody);
        }


        public async Task<Result<IReadOnlyCollection<string>>> GetUserIdsInRoleAsync(string Role, CancellationToken cancellationToken)
        {
            IReadOnlyCollection<string> ids = await (
                                                      from ur in _context.UserRoles
                                                      join r in _context.Roles on ur.RoleId equals r.Id
                                                      where r.Name == Role
                                                      select ur.UserId
                                                   ).Distinct().ToListAsync(cancellationToken);

            return ids;


        }


    }
}
 