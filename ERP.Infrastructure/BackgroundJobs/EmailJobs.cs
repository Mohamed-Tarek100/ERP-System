using ERP.Application.Common.Interfaces;
using ERP.Infrastructure.Identity;
using ERP.Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Identity;

namespace ERP.Infrastructure.BackgroundJobs;

public class EmailJobs(
    UserManager<AppUser> userManager,
    IEmailNotification emailNotification,
    IEmailBodyBuilder emailBodyBuilder)
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly IEmailNotification _emailNotification = emailNotification;
    private readonly IEmailBodyBuilder _emailBodyBuilder = emailBodyBuilder;

    public async Task SendConfirmationEmailAsync(string userId,string code)
    {
        
    }
}