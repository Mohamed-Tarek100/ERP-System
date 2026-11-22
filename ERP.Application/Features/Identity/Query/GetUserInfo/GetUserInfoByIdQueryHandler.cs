using ERP.Abstractions.Responses;
using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Identity.Dtos;
using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Query.GetUserInfo
{
    public class GetUserInfoByIdQueryHandler(IIdentityService identityService,ILogger<GetUserInfoByIdQueryHandler>logger) : IRequestHandler<GetUserInfoByIdQuery, Result<UserAccountResponseInfo>>
    {
        private readonly IIdentityService _identityService = identityService;
        private readonly ILogger<GetUserInfoByIdQueryHandler> _logger = logger;

        public async Task<Result<UserAccountResponseInfo>> Handle(GetUserInfoByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _identityService.GetUserByIdAsync(request.userId,cancellationToken);

            if(user.IsError)
            {
                _logger.LogError("user not found ");
                return user!.Errors;
            }

            var result = new UserAccountResponseInfo { UserId = user.Value.UserId, Email = user.Value.Email, FirstName = user.Value.FirstName, LastName = user.Value.LasyName, Roles = user.Value.Roles };


            return result;


        }
    }
}
