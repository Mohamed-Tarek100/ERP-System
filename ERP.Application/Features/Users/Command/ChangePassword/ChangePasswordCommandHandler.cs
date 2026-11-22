using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.ChangePassword
{
    public class ChangePasswordCommandHandler(IUserSerivce userSerivce,IUser user) : IRequestHandler<ChangePasswordCommand, Result>
    {
        private readonly IUserSerivce _userSerivce = userSerivce;
        private readonly IUser _user = user;

        public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {

            return await _userSerivce.ChangePasswordAsync(_user.Id!, request.oldPassword, request.newPassword, cancellationToken);
        }
    }
}
