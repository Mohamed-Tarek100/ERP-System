using ERP.Application.Features.Identity;
using ERP.Application.Features.Identity.Dtos;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface ITokenProvider
    {
        Task<Result<TokenResponse>> GenerateJwtTokenAsync(AppUserDto user, CancellationToken ct = default);

        

        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
