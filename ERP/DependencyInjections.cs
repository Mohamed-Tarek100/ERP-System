using ERP.Api.Hub;
using ERP.Api.Services;
using ERP.Application.Common.Interfaces;

namespace ERP.Api
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
        {


            services.AddCustomProblemDetails()
                    .AddIdentityInfrastructure();

            services.AddScoped<INotificationPusherRealTime, SignalRNotificationPusher>();
            services.AddHttpContextAccessor();
            
            services.AddScoped<IUser, CurrentUser>();


            return services;
        }

        public static IServiceCollection AddCustomProblemDetails(this IServiceCollection services)
        {
            services.AddProblemDetails(options => options.CustomizeProblemDetails = (context) =>
            {
                context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
                context.ProblemDetails.Extensions.Add("requestId", context.HttpContext.TraceIdentifier);
            });

            return services;
        }

        public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IUser, CurrentUser>();
            
            return services;
        }

    }
}
