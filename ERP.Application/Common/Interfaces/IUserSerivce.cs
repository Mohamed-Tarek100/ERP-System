using ERP.Application.Common.Models;
using ERP.Application.Features.Identity.Dtos;
using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface IUserSerivce
    {
        public Task<Result<PaginatedList<UserDto>>> GetUsers(int PageNumber,int PageSize,CancellationToken cancellationToken);

        public Task<Result> ChangePasswordAsync(string UserId,string oldPassword, string newPassword,CancellationToken cancellationToken);

        public Task<Result<UserDto>> GetUserAsync(string UserId,CancellationToken cancellationToken);

        public Task<Result> AssignNewUserAsync(string FirstName, string LastName, string Email, IList<string> Roles, CancellationToken cancellationToken);

        public Task<Result> SetupAccountUser(string email, string password, string code, CancellationToken cancellationToken);

        public Task<Result<Updated>> UpdatedUserAsync(string id, string? FirstName, string? LastName, IList<string>? Roles, CancellationToken cancellationToken);
    }
}
