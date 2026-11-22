using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;


namespace ERP.Application.Common.Errors
{
    public static class ApplicationErrors
    {
        public static Domain.Features.Result. Error InvalidRefreshToken =>
    Domain.Features.Result.Error.Validation(
        "RefreshToken.Expiry.Invalid",
        "Expiry must be in the future.");

        public static readonly Domain.Features.Result.Error ExpiredAccessTokenInvalid = Domain.Features.Result.Error.Conflict(
             code: "Auth.ExpiredAccessToken.Invalid",
             description: "Expired access token is not valid.");

        public static readonly Domain.Features.Result.Error UserIdClaimInvalid = Domain.Features.Result.Error.Conflict(
            code: "Auth.UserIdClaim.Invalid",
            description: "Invalid userId claim.");

        public static readonly Domain.Features.Result.Error RefreshTokenExpired = Domain.Features.Result.Error.Conflict(
            code: "Auth.RefreshToken.Expired",
            description: "Refresh token is invalid or has expired.");

        public static readonly Domain.Features.Result.Error UserNotFound = Domain.Features.Result.Error.NotFound(
            code: "Auth.User.NotFound",
            description: "User not found.");

        public static readonly Domain.Features.Result.Error TokenGenerationFailed = Domain.Features.Result.Error.Failure(
            code: "Auth.TokenGeneration.Failed",
            description: "Failed to generate new JWT token.");
        public static readonly Domain.Features.Result.Error DuplicatedEmail = Domain.Features.Result.Error.Conflict(
            code: "Auth.Register.Failed",
            description: "Email Is Already Exist");

        public static readonly Domain.Features.Result.Error DuplicatedRole = Domain.Features.Result.Error.Conflict(
            code: "Role.create.conflict",
            description: "Role With This Name Is Already Exist");
        public static readonly Domain.Features.Result.Error DuplicatedName = Domain.Features.Result.Error.Conflict(
            code: "Name.conflict",
            description: "This Name Is Already Exist");

        public static readonly Domain.Features.Result.Error InvalidPermissions = Domain.Features.Result.Error.Validation(
            code: "Permissions.invalid",
            description: "Invalid , This PErmissions Not Found In System ");

        public static readonly Domain.Features.Result.Error PermissionFieldEmpty = Domain.Features.Result.Error.Validation(
            code: "Permissions.invalid",
            description: "Invalid , This PErmissions can not be empty ");
        public static readonly Domain.Features.Result.Error NoThingToUpdate = Domain.Features.Result.Error.Validation(
            code: "Update Role .invalid",
            description: "Invalid ,Name and Permissiong Can not Be null ");

        public static readonly Domain.Features.Result.Error CreateRoleFailed = Domain.Features.Result.Error.Failure(
            code: "Role.Create.Failed",
            description: "Create Role Failed");

        public static readonly Domain.Features.Result.Error UpdateRoleNameFailed = Domain.Features.Result.Error.Failure(
            code: "Role.Update .Name.Failed",
            description: "Update Role Name  Failed");
        public static readonly Domain.Features.Result.Error UpdateRolePermissionsFailed = Domain.Features.Result.Error.Failure(
            code: "Role.Update .Permissions.Failed",
            description: "Update Role PErmissions Failed");

        public static readonly Domain.Features.Result.Error DepartmentsNotFound = Domain.Features.Result.Error.NotFound(
            code: "Departments.Go Wrong",
            description: "Not Departments Found !");
        public static readonly Domain.Features.Result.Error CustomerNotFound = Domain.Features.Result.Error.NotFound(
            code: "Customer.Go Wrong",
            description: "Not Customers Found !");

        public static readonly Domain.Features.Result.Error EmployeeNotFound = Domain.Features.Result.Error.NotFound(
            code: "Employee not found",
            description: "Employee not found in your system!");
        public static readonly Domain.Features.Result.Error AlreadyDeleted = Domain.Features.Result.Error.Conflict(
            code: "Delete conflict",
            description: "Employee is already deleted before  !!!");
        public static readonly Domain.Features.Result.Error TaxIdExist = Domain.Features.Result.Error.Conflict(
            code: "Tax ID conflict",
            description: "Tax ID is already exist!!!");
        public static readonly Domain.Features.Result.Error SkuDuplicated = Domain.Features.Result.Error.Conflict(
            code: "Sku conflict",
            description: "Sku is already exist!!!");
        public static readonly Domain.Features.Result.Error CategoryIDNotFound = Domain.Features.Result.Error.Validation(
            code: "Category id .invalid",
            description: "Category ID Not Found!!!");
        public static readonly Domain.Features.Result.Error ProductNotFound = Domain.Features.Result.Error.Validation(
            code: "Product .invalid",
            description: "Product Not Found!!!");
        public static readonly Domain.Features.Result.Error PaymentTermsNotFound = Domain.Features.Result.Error.Validation(
            code: "PaymentTerms .invalid",
            description: "Payment Terms Not Found!!!");
        public static readonly Domain.Features.Result.Error SupplierNotFound = Domain.Features.Result.Error.Validation(
            code: "Supplier .invalid",
            description: "Supplier Not Found!!!");
        public static readonly Domain.Features.Result.Error DuplicatedCompanyName = Domain.Features.Result.Error.Validation(
            code: "Company Name .invalid",
            description: "Comany name is already exist!!!");
        public static readonly Domain.Features.Result.Error PurchaseOrderNotFound = Domain.Features.Result.Error.Validation(
            code: "Purchase Order .invalid",
            description: "Purchase Order Not Found");
        public static readonly Domain.Features.Result.Error InvalidStatus = Domain.Features.Result.Error.Validation(
            code: "Purchase Order status .invalid",
            description: "Purchase Order status is invalid");
       
        public static readonly Domain.Features.Result.Error EmailNotFound = Domain.Features.Result.Error.Validation(
            code: "Email.Not Found",
            description: "this email not found");
       

     

 
    }
}
