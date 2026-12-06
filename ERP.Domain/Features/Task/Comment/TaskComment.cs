using ERP.Domain.Common;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Task.Comment
{
    public class TaskComment:AuditableEntity
    {
        public Guid TaskId { get; private set; }
        public string AuthorId { get; private set; } // FK to ApplicationUser in infra layer
        public string Body { get; private set; }

        private TaskComment() { }

        private TaskComment(Guid id, Guid taskId, string authorId, string body) : base(id)
        {
            TaskId = taskId;
            AuthorId = authorId;
            Body = body;
        }

        public static Result<TaskComment> Create(Guid id, Guid taskId, string authorId, string body)
        {
            if (id == Guid.Empty) return TaskError.IdRequired;
            if (taskId == Guid.Empty) return TaskError.IdRequired;
            if (string.IsNullOrWhiteSpace(authorId)) return TaskError.CommentAuthorRequired;
            if (string.IsNullOrWhiteSpace(body)) return TaskError.CommentBodyRequired;

            return new TaskComment(id, taskId, authorId, body.Trim());
        }

        // only the author can edit (moderators can only delete)
        public Result<Updated> Edit(string editorId, string newBody)
        {
            if (editorId != AuthorId) return TaskError.OnlyAuthorCanEdit;
            if (string.IsNullOrWhiteSpace(newBody)) return TaskError.CommentBodyRequired;

            Body = newBody.Trim();
            return Result.Result.Updated;
        }

        public bool CanDelete(string userId, bool isProjectOwner, bool isAdmin) =>
            userId == AuthorId || isProjectOwner || isAdmin;
    }
}
