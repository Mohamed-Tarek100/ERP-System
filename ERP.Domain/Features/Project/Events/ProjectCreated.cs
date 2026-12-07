using ERP.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Project.Events
{
    public sealed class ProjectCreated(Guid ProjectId, string Name, string OwnerId) : DomainEvent;
    
}
