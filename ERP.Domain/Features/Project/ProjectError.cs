using ERP.Domain.Features.Project.Enums;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Project
{
    public static class ProjectError
    {
        public static readonly Error NameRequired =
          Error.Validation(
              "Project.Name.Required",
              "Project name is required.");

        public static readonly Error NameTooLong =
            Error.Validation(
                "Project.Name.TooLong",
                "Project name cannot exceed 100 characters.");

        public static readonly Error DescriptionRequired =
            Error.Validation(
                "Project.Description.Required",
                "Project description is required.");

        public static readonly Error DescriptionTooLong =
            Error.Validation(
                "Project.Description.TooLong",
                "Project description cannot exceed 1000 characters.");

        public static readonly Error OwnerIdRequired =
            Error.Validation(
                "Project.OwnerId.Required",
                "Project owner is required.");
        public static readonly Error IdRequired =
            Error.Validation(
                "Project.Id.Required",
                "Project Id is required.");

        public static readonly Error InvalidStartDate =
            Error.Validation(
                "Project.StartDate.Invalid",
                "Project start date cannot be in the past.");

        public static readonly Error InvalidDueDate =
            Error.Validation(
                "Project.DueDate.Invalid",
                "Project due date must be after the start date.");
        public static readonly Error InvalidNewState =
            Error.Validation(
                "Project.State.Invalid",
                "Project State Is Invalid");

        public static Error InvalidStateTransition(ProjectStatus current, ProjectStatus next) => Error.Conflict(
        code: "ProjectErrors.InvalidStateTransition",
        description: $"Project Invalid State transition from '{current}' to '{next}'.");

        public static readonly Error MemberUserIdRequired = Error.Validation("Project.Member.UserId.Required", "Member user id is required.");
        public static readonly Error InvalidMemberRole = Error.Validation("Project.Member.Role.Invalid", "Invalid member role.");
        public static readonly Error MemberAlreadyExists = Error.Conflict("Project.Member.Exists", "User is already a member of this project.");
        public static readonly Error MemberNotFound = Error.NotFound("Project.Member.NotFound", "Member not found.");
        public static readonly Error CannotRemoveOwner = Error.Conflict("Project.Member.CannotRemoveOwner", "The project owner cannot be removed.");

    }
}
