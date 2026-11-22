using ERP.Abstractions.Responses;
using ERP.Application.Features.Identity.Dtos;
using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Query.GetUserInfo
{
    public sealed record GetUserInfoByIdQuery(string userId) : IRequest<Result<UserAccountResponseInfo>>;
    
}
