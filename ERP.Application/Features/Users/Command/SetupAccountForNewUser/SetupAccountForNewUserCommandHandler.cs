using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.SetupAccountForNewUser
{
    public class SetupAccountForNewUserCommandHandler(IUserSerivce userSerivce) : IRequestHandler<SetupAccountForNewUserCommand,Result>
    {
        private readonly IUserSerivce _userSerivce = userSerivce;

        public async Task<Result> Handle(SetupAccountForNewUserCommand request, CancellationToken cancellationToken)
        {
            return await _userSerivce.SetupAccountUser(request.email, request.password, request.code,cancellationToken);
        }
    }
}
