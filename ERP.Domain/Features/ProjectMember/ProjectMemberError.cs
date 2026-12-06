using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;


namespace ERP.Domain.Features.ProjectMember
{
    public static class ProjectMemberError
    {
        public static readonly Error HasActiveTasks = Error.Conflict("Project.HasActiveTasks", "Project has active tasks. Archive it or complete/reassign its tasks first.");

        // members
        public static readonly Error MemberUserIdRequired = Error.Validation("Project.Member.UserId.Required", "Member user id is required.");
        public static readonly Error InvalidMemberRole = Error.Validation("Project.Member.Role.Invalid", "Invalid member role.");
        public static readonly Error MemberAlreadyExists = Error.Conflict("Project.Member.Exists", "User is already a member of this project.");
        public static readonly Error MemberNotFound = Error.NotFound("Project.Member.NotFound", "Member not found.");
        public static readonly Error CannotRemoveOwner = Error.Conflict("Project.Member.CannotRemoveOwner", "The project owner cannot be removed.");
    }
}
