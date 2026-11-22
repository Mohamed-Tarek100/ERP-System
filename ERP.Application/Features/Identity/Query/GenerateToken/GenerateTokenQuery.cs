using ERP.Application.Features.Identity.Dtos;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Query.GenerateToken
{
    public record GenerateTokenQuery(string Email, string Password) : IRequest<Result<TokenResponse>>;
    
}
