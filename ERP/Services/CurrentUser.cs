using ERP.Application.Common.Interfaces;
using System.Security.Claims;

namespace ERP.Api.Services
{
    public class CurrentUser(IHttpContextAccessor httpContext) : IUser
    {
        private readonly IHttpContextAccessor _httpContext = httpContext;

        public string? Id => _httpContext.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
