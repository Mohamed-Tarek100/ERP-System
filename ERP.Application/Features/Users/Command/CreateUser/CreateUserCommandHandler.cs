using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.CreateUser
{
    public class CreateUserCommandHandler(IUserSerivce userSerivce) : IRequestHandler<CreateUserCommand, Result>
    {
        private readonly IUserSerivce _userSerivce = userSerivce;

        public Task<Result> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            return _userSerivce.AssignNewUserAsync(request.FirstName, request.LastName, request.Email, request.Roles, cancellationToken);
        }
    }
}
