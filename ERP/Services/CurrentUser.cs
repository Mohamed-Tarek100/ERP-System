using ERP.Application.Common.Interfaces;
using System.Security.Claims;

namespace ERP.Api.Services
{
    public class CurrentUser(IHttpContextAccessor httpContext) : IUser
    {
        private readonly IHttpContextAccessor _httpContext = httpContext;

        public string? Id => _httpContext.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier);

        // public string? Id =>
        //_httpContext.HttpContext?
        //    .User
        //    .FindFirstValue(ClaimTypes.NameIdentifier);
        //    public string? Id =>
        //_httpContext.HttpContext?.User.FindFirstValue("nameid");
        //public string? Id
        //{
        //    get
        //    {
        //        var user = _httpContext.HttpContext?.User;

        //        var isAuthenticated = user?.Identity?.IsAuthenticated;

        //        var claims = user?.Claims
        //            .Select(c => new { c.Type, c.Value })
        //            .ToList();

        //        var id = user?.FindFirstValue(
        //            ClaimTypes.NameIdentifier);

        //        return id;
        //    }
        //}
    }
}
