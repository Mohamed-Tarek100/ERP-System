using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.ResetPassword
{
    public class ResetPasswordCommandHandler (IIdentityService identityService): IRequestHandler<ResetPasswordCommand, Result>
    {
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.ResetPasswordAsync(request.email,request.code,request.newPassword);
        }
    }
}
