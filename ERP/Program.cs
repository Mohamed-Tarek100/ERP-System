
using ERP.Api;
using ERP.Api.Hub;
using ERP.Application;
using ERP.Infrastructure;
using ERP.Infrastructure.Identity.Constants;
using ERP.Infrastructure.Identity.Models;
using Hangfire;
using HangfireBasicAuthenticationFilter;
using Microsoft.AspNetCore.Identity;

namespace ERP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddPresentation(builder.Configuration)
                           .AddApplication()
                           .AddInfrastructure(builder.Configuration);
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
               // app.UseHangfireDashboard("/jobs");
            }
            app.UseHangfireDashboard("/jobs", new DashboardOptions
            {
                Authorization = [
                     new HangfireCustomBasicAuthenticationFilter
                     {
                         User=app.Configuration.GetValue<string>("HangfireSettings:Username"),
                         Pass=app.Configuration.GetValue<string>("HangfireSettings:Password")
                     }
                    ]
            });
            app.UseHttpsRedirection();
            app.UseAuthentication();

            app.UseAuthorization();
            


            app.MapControllers();

            app.MapHub<NotificationHub>("/hubs/notifications");

            app.Run();
        }
    }
}
