using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.UpdateUser
{
    public class UpdateUserCommandHandler(IUserSerivce userSerivce) : IRequestHandler<UpdateUserCommand, Result<Updated>>
    {
        private readonly IUserSerivce _userSerivce = userSerivce;

        public async Task<Result<Updated>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = _userSerivce.UpdatedUserAsync(request.id, request.FirstName, request.LastName, request.Roles, cancellationToken);

            return await user;
        }
    }
}
