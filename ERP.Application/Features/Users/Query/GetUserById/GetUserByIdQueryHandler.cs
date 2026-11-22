using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Query.GetUserById
{
    public class GetUserByIdQueryHandler (IUserSerivce userSerivce): IRequestHandler<GetUserByIdQuery, Result<UserDto>>
    {
        private readonly IUserSerivce _userSerivce = userSerivce;

        public async Task<Result<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _userSerivce.GetUserAsync(request.Id, cancellationToken);

            return user;
        }
    }
}
