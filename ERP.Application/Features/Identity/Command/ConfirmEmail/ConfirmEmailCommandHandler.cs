using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.ConfirmEmail
{
    public class ConfirmEmailCommandHandler(IIdentityService identityService) : IRequestHandler<ConfirmEmailCommand, Result<bool>>
    {
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result<bool>> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.ConfirmEmail(request.UserId, request.Code);
        }
    }
}
