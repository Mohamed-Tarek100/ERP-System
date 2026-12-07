using ERP.Application.Features.Identity;
using ERP.Application.Features.Identity.Dtos;
using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface IIdentityService
    {
        Task<bool> IsInRoleAsync(string UserId, string Role);
        Task<bool> AuthrizeAsync(string UserId, string PolicyName);

        Task<Result<AppUserDto>>AuthenticateAsync(string email, string Password);
        Task<Result<bool>>Register(string email, string Password,string FirstName,string LastName);
        Task<Result<bool>>ConfirmEmail(string UserId,string Code);
        Task<Result<bool>>ResendConfirmEmail(string Email);
          
        Task<Result<AppUserDto>>GetUserByIdAsync(string UserId,CancellationToken ct); 

        Task<string?>GetUserNameAsync(string userId);

        Task<Result>SendResentPasswordCodeAsync(string Email);
        Task<Result>ResetPasswordAsync(string Email,string code,string newPassword);


        Task<Result<IReadOnlyCollection<string>>> GetUserIdsInRoleAsync(string Role, CancellationToken cancellationToken);



    }
}
