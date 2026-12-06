using ERP.Domain.Features.Result;
using ERP.Domain.Features.Task.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using TaskStatus = System.Threading.Tasks.TaskStatus;

namespace ERP.Domain.Features.Task
{
    public static class TaskError
    {
        public static readonly Error IdRequired = Error.Validation("Task.Id.Required", "Id is required.");
        public static readonly Error ProjectIdRequired = Error.Validation("Task.ProjectId.Required", "Project is required.");
        public static readonly Error TitleRequired = Error.Validation("Task.Title.Required", "Title is required.");
        public static readonly Error DescriptionRequired = Error.Validation("Task.Description.Required", "Description is required.");
        public static readonly Error InvalidPriority = Error.Validation("Task.Priority.Invalid", "Invalid priority.");
        public static readonly Error InvalidStatus = Error.Validation("Task.Status.Invalid", "Invalid status.");
        public static readonly Error InvalidDueDate = Error.Validation("Task.DueDate.Invalid", "Due date cannot be in the past.");
        public static readonly Error NotFound = Error.NotFound("Task.NotFound", "Task not found.");

        public static Error InvalidStatusTransition(Enums.TaskStatus from, Enums.TaskStatus to) =>
            Error.Conflict("Task.Status.InvalidTransition", $"Cannot change status from {from} to {to}.");

        // comments
        public static readonly Error CommentAuthorRequired = Error.Validation("Comment.Author.Required", "Author is required.");
        public static readonly Error CommentBodyRequired = Error.Validation("Comment.Body.Required", "Comment body is required.");
        public static readonly Error CommentNotFound = Error.NotFound("Comment.NotFound", "Comment not found.");
        public static readonly Error OnlyAuthorCanEdit = Error.Forbidden("Comment.OnlyAuthorCanEdit", "Only the author can edit this comment.");
    }
}
