using ERP.Domain.Common;
using ERP.Domain.Features.Result;
using ERP.Domain.Features.Task.Comment;
using ERP.Domain.Features.Task.Enums;
using ERP.Domain.Features.Task.Events;
using System;
using System.Collections.Generic;
using System.Text;
using TaskStatus = ERP.Domain.Features.Task.Enums.TaskStatus;

namespace ERP.Domain.Features.Task
{
    public class Task:AuditableEntity
    {


        private readonly List<TaskComment> _comments = [];

        public Guid ProjectId { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public string? AssigneeId { get; private set; } // FK to ApplicationUser in infra layer
        public TaskPriority Priority { get; private set; }
        public DateOnly DueDate { get; private set; }
        public TaskStatus Status { get; private set; }

        public IReadOnlyCollection<TaskComment> Comments => _comments.AsReadOnly();

        private Task() { }

        private Task(Guid id, Guid projectId, string title, string description, string? assigneeId,
            TaskPriority priority, DateOnly dueDate, TaskStatus status) : base(id)
        {
            ProjectId = projectId;
            Title = title;
            Description = description;
            AssigneeId = assigneeId;
            Priority = priority;
            DueDate = dueDate;
            Status = status;
        }

        public static Result<Task> Create(Guid id, Guid projectId, string title, string description,
            string? assigneeId, TaskPriority priority, DateOnly dueDate, TaskStatus status = TaskStatus.ToDo)
        {
            if (id == Guid.Empty) return TaskError.IdRequired;
            if (projectId == Guid.Empty) return TaskError.ProjectIdRequired;
            if (string.IsNullOrWhiteSpace(title)) return TaskError.TitleRequired;
            if (string.IsNullOrWhiteSpace(description)) return TaskError.DescriptionRequired;
            if (!Enum.IsDefined(priority)) return TaskError.InvalidPriority;
            if (!Enum.IsDefined(status)) return TaskError.InvalidStatus;
            if (dueDate < DateOnly.FromDateTime(DateTime.UtcNow)) return TaskError.InvalidDueDate;

            var task = new Task(id, projectId, title.Trim(), description.Trim(),
                string.IsNullOrWhiteSpace(assigneeId) ? null : assigneeId, priority, dueDate, status);

            task.AddDomainEvent(new TaskCreated());
            return task;
        }

        
        public Result<Updated> Update(string title, string description, string? assigneeId,
            TaskPriority priority, DateOnly dueDate)
        {
            if (string.IsNullOrWhiteSpace(title)) return TaskError.TitleRequired;
            if (string.IsNullOrWhiteSpace(description)) return TaskError.DescriptionRequired;
            if (!Enum.IsDefined(priority)) return TaskError.InvalidPriority;

            Title = title.Trim();
            Description = description.Trim();
            AssigneeId = string.IsNullOrWhiteSpace(assigneeId) ? null : assigneeId;
            Priority = priority;
            DueDate = dueDate;
            return Result.Result.Updated;
        }

        
        public Result<Updated> UpdateStatus(TaskStatus newStatus)
        {
            if (!Enum.IsDefined(newStatus)) return TaskError.InvalidStatus;
            if (!CanTransitionTo(newStatus)) return TaskError.InvalidStatusTransition(Status, newStatus);

            Status = newStatus;
            if (newStatus == TaskStatus.Done) AddDomainEvent(new TaskCompleted());
            return Result.Result.Updated;
        }

        public bool CanTransitionTo(TaskStatus newStatus) =>
            (Status, newStatus) switch
            {
                (TaskStatus.ToDo, TaskStatus.InProgress) => true,
                (TaskStatus.InProgress, TaskStatus.Blocked) => true,
                (TaskStatus.InProgress, TaskStatus.Done) => true,
                (TaskStatus.InProgress, TaskStatus.ToDo) => true,
                (TaskStatus.Blocked, TaskStatus.InProgress) => true,
                (TaskStatus.Done, TaskStatus.InProgress) => true, // reopen
                _ => false
            };

       
        public bool IsActive => Status != TaskStatus.Done;

        // ---------- Comments ----------
        public Result<TaskComment> AddComment(string authorId, string body)
        {
            var comment = TaskComment.Create(Guid.NewGuid(), Id, authorId, body);
            if (comment.IsError) return comment.Errors;

            _comments.Add(comment.Value);
            return comment.Value;
        }

        // ---------- Permission helpers ----------
        public bool IsAssignee(string userId) => AssigneeId == userId;


    }
}
