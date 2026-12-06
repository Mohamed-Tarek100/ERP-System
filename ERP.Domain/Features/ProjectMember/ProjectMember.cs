using ERP.Domain.Common;
using ERP.Domain.Features.Project;
using ERP.Domain.Features.Project.Enums;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.ProjectMember
{
    public class ProjectMember:AuditableEntity
    {
        public Guid ProjectId { get; private set; }
        public string UserId { get; private set; }   // FK to ApplicationUser in infra layer
        public ProjectMemberRole Role { get; private set; }

        private ProjectMember() { }

        private ProjectMember(Guid id, Guid projectId, string userId, ProjectMemberRole role) : base(id)
        {
            ProjectId = projectId;
            UserId = userId;
            Role = role;
        }

        public static Result<ProjectMember> Create(Guid id, Guid projectId, string userId, ProjectMemberRole role)
        {
            if (id == Guid.Empty) return ProjectError.IdRequired;
            if (projectId == Guid.Empty) return ProjectError.IdRequired;
            if (string.IsNullOrWhiteSpace(userId)) return ProjectMemberError.MemberUserIdRequired;
            if (!Enum.IsDefined(role)) return ProjectMemberError.InvalidMemberRole;

            return new ProjectMember(id, projectId, userId, role);
        }

        public Result<Updated> ChangeRole(ProjectMemberRole role)
        {
            if (!Enum.IsDefined(role)) return ProjectMemberError.InvalidMemberRole;
            Role = role;
            return Result.Result.Updated;
        }
    }
}
