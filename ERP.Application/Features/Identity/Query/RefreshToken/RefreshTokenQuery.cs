using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Query.RefreshToken
{
    public sealed record RefreshTokenQuery(string expiresAccessToken, string RefreshToken) : IRequest<Result<TokenResponse>>;
    
}
