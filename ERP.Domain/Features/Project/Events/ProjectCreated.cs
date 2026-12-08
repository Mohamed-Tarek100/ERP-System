using ERP.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ERP.Domain.Features.Project.Events
{
    public sealed class ProjectCreated(Guid projectId, string name, string ownerId) : DomainEvent
    {
        public Guid ProjectId { get; } = projectId;

        public string Name { get; } = name;

        public string OwnerId { get; } = ownerId;
    }
    
}
