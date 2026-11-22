using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Errors
{
    public static class InfrastructureErrors
    {
        public static Domain.Features.Result.Error InvalidCode =>
    Domain.Features.Result.Error.Validation(
        "Confirm Email.code.Invalid",
        "Verfication Code Is Invalid.");
        public static Domain.Features.Result.Error DuplicatedConfirmationEmail =>
    Domain.Features.Result.Error.Conflict(
        "Confirm Email.invalid",
        "Email is elready confirmed.");
        public static Domain.Features.Result.Error EmailNotConfimrd =>
    Domain.Features.Result.Error.Failure(
        "Confirm Email.invalid",
        "Email is Not confirmed.");

        public static Domain.Features.Result.Error RoleNotFound =>
    Domain.Features.Result.Error.Conflict(
        "role details.invalid",
        "Role Not Found");
        public static Domain.Features.Result.Error LockoutUser =>
    Domain.Features.Result.Error.Unauthorized(
        "Login.Go Worng",
        "User Account Locked Out , Please Try After 5 Minutes");

        public static Domain.Features.Result.Error InvalidRoles =>
    Domain.Features.Result.Error.Validation(
        "Assign Roles.Go Worng",
        "There are role or more not found in system");
      
    }
}
