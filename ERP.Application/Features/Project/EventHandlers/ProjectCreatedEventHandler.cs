using ERP.Domain.Features.Project.Events;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Project.EventHandlers
{
    public class ProjectCreatedEventHandler : INotificationHandler<ProjectCreated>
    {
        public Task Handle(ProjectCreated notification, CancellationToken cancellationToken)
        {
            // 1 -> 
        }
    }
}
