using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.ForgetPassword
{
    public class ForgetPasswordCommandHandler (IIdentityService identityService): IRequestHandler<ForgetPasswordCommand, Result>
    {
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result> Handle(ForgetPasswordCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.SendResentPasswordCodeAsync(request.email);
        }
    }
}
