using ERP.Application.Common.Interfaces;
using ERP.Application.Features.PurchaseOrder.Jobs;
using ERP.Infrastructure.BackgroundJobs;
using ERP.Infrastructure.Data;
using ERP.Infrastructure.Data.Interceptor;
using ERP.Infrastructure.Helpers;
using ERP.Infrastructure.Identity;
using ERP.Infrastructure.Identity.AuthorizationFilters;
using ERP.Infrastructure.Identity.Models;
using ERP.Infrastructure.Options;
using ERP.Infrastructure.Services;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Experimental;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ERP.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddSingleton<IPhoneValidator, PhoneValidatorService>();

            //services.Configure<JwtOptions>(configuration.GetSection("Jwt"));

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            ArgumentNullException.ThrowIfNull(connectionString);

            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();

            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

            services.AddOptions<JwtOptions>()
                .BindConfiguration("JwtSettings")
                .ValidateDataAnnotations()
                .ValidateOnStart();

            var jwtSetting = configuration.GetSection("JwtSettings").Get<JwtOptions>();

            services.AddIdentity<AppUser, ApplicationRole>(options =>
            {
                // Configure Password Settings
                options.Password.RequiredLength = 9;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequiredUniqueChars = 1;
                options.SignIn.RequireConfirmedAccount = false;
                options.User.RequireUniqueEmail = true;

                // Default Lockout settings.
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

            })
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders()
.AddSignInManager();


            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
               

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    ValidIssuer = jwtSetting?.Issuer,
                    ValidAudience = jwtSetting?.Audience,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSetting!.Secret))
                };

              
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) &&
                            path.StartsWithSegments("/hubs/notifications"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });


            services.AddHybridCache(options => options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(10), // L2, L3
                LocalCacheExpiration = TimeSpan.FromSeconds(30), // L1
            });

            // Add Hangfire services.
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection")));

            QuestPDF.Settings.License =
    QuestPDF.Infrastructure.LicenseType.Community;

            // Add the processing server as IHostedService
            services.AddHangfireServer(options =>
            {
                options.Queues = HangfireQueues.All;
            });


            services.Configure<EmailOptions>(configuration.GetSection("MailSettings"));

            services.AddScoped<EmailSenderService>();
            services.AddScoped<PurchaseOrderJobs>();
            services.AddScoped<IPurchaseOrderEmailScheduler, HangfirePurchaseOrderEmailScheduler>();

            services.AddScoped<IEmailNotification>( sp => sp.GetRequiredService<EmailSenderService>());

            services.AddScoped<IEmailSender>(sp => sp.GetRequiredService<EmailSenderService>());
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<ITokenProvider, TokenProvider>();
            services.AddScoped<IUserSerivce, UserService>();
            services.AddScoped<IPermissionService,PermissionService>();
            services.AddScoped<IRoleService,RoleService>();
            services.AddScoped<IEmailBodyBuilder, EmailBodybuilder>();
            services.AddScoped<IPurchaseOrderPdfGenerator, PurchaseOrderPdfGenerator>();
            
            
            services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();
            services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
            services.AddSignalR();
           
            services.AddScoped<INotificationService, NotificationService>();

            services.AddHttpContextAccessor();

            return services;
        }
    }
}
