using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Identity.Dtos;
using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Query.GetUsers
{
    public class GetUsersQueryHandler (IUserSerivce userSerivce): IRequestHandler<GetUsersQuery, Result<PaginatedList<UserDto>>>
    {
        private readonly IUserSerivce _userSerivce = userSerivce;

        public async  Task<Result<PaginatedList<UserDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            return await _userSerivce.GetUsers(request.page, request.PageSize, cancellationToken);
        }
    }
}
