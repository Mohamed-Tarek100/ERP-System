using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.Register
{
    public class RegisterCommandHandler( IIdentityService identityService) : IRequestHandler<RegisterCommand, Result<bool>>
    {
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result<bool>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.Register(request.Email, request.Password,request.FirstName,request.LastName);
        }
    }
}
