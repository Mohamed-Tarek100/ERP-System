using ERP.Domain.Common;
using ERP.Domain.Features.Product;
using ERP.Domain.Features.Project.Enums;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace ERP.Domain.Features.Project
{
    public class Project:AuditableEntity
    {

        public string Name { get; private set; }
        public string Description { get; private set; }
        public string OwnerId { get; private set; } // fk with application user in infra layer 

        public DateOnly StartDate { get; private set; }
        public DateOnly DueDate { get; private set; }

        public ProjectStatus ProjectStatus { get; set; }

        private readonly List<ProjectMember.ProjectMember> _members = [];
        public IReadOnlyCollection<ProjectMember.ProjectMember> Members => _members.AsReadOnly();


        private Project()
        {
            
        }

        private Project(Guid Id,string name,string description,string ownerId,DateOnly startDate,DateOnly dueDate,ProjectStatus projectStatus):base(Id)
        {
            Name = name;
            Description= description;
            OwnerId = ownerId;
            StartDate = startDate;
            DueDate = dueDate;
            ProjectStatus = projectStatus;
            
        }


        public static Result<Project> Create(Guid Id,string name,string description,string ownerId,DateOnly startDate,DateOnly dueDate,ProjectStatus projectStatus)
        {

            if(Id == Guid.Empty)
            {
                return ProjectError.IdRequired;
            }


            if (string.IsNullOrWhiteSpace(name))
                return ProjectError.NameRequired;

            
            
            if (string.IsNullOrWhiteSpace(description))
                return ProjectError.DescriptionRequired;

          
            if (string.IsNullOrWhiteSpace(ownerId))
                return ProjectError.OwnerIdRequired;

           
            if (startDate < DateOnly.FromDateTime(DateTime.UtcNow))
                return ProjectError.InvalidStartDate;

            if (dueDate <= startDate)
                return ProjectError.InvalidDueDate;



            return new Project(Id,name,description.Trim().Trim(),ownerId,startDate,dueDate,projectStatus);
        }


        public Result<Updated> UpdateState(ProjectStatus newState)
        {

            if(!ProjectStatus.IsDefined(newState))
            {
                return ProjectError.InvalidNewState;
            }

            if (!CanTransitionTo(newState))
            {
                return ProjectError.InvalidStateTransition(ProjectStatus, newState);
            }

            ProjectStatus = newState;

            return Result.Result.Updated;
        }

        public bool CanTransitionTo(ProjectStatus newStatus)
        {
            return (ProjectStatus, newStatus) switch
            {
                (ProjectStatus.Planned, ProjectStatus.Active) => true,

                (ProjectStatus.Planned, ProjectStatus.OnHold) => true,

                (ProjectStatus.Active, ProjectStatus.OnHold) => true,

                (ProjectStatus.OnHold, ProjectStatus.Active) => true,

                (ProjectStatus.Active, ProjectStatus.Completed) => true,

                (ProjectStatus.OnHold, ProjectStatus.Completed) => true,

                _ => false
            };
        }


        public Result<Updated> AddMember(string userId, ProjectMemberRole role)
        {
            if (_members.Any(m => m.UserId == userId))
                return ProjectError.MemberAlreadyExists;

            var member = ProjectMember.ProjectMember.Create(Guid.NewGuid(), Id, userId, role);
            if (member.IsError) return member.Errors;

            _members.Add(member.Value);
            return Result.Result.Updated;
        }

        
    }
}
