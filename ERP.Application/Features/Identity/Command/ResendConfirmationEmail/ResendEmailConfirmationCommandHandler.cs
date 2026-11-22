using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.ResendConfirmationEmail
{
    public class ResendEmailConfirmationCommandHandler(IIdentityService identityService ) : IRequestHandler<ResendConfirmatiomEmailCommand, Result<bool>>
    {
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result<bool>> Handle(ResendConfirmatiomEmailCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.ResendConfirmEmail(request.Email);
        }
    }
}
