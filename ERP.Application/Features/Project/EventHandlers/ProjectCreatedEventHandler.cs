using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Project.Events;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Project.EventHandlers
{
    public class ProjectCreatedEventHandler(INotificationService notificationService) : INotificationHandler<ProjectCreated>
    {
        private readonly INotificationService _notificationService = notificationService;

        public async Task Handle(ProjectCreated notification, CancellationToken cancellationToken)
        {
            // \\
            //
           await _notificationService.SendAsync(notification.OwnerId, "New Project!", body: $"New Project Created With Name {notification.Name}",
               type: "ProjectCreated", data: new { notification.ProjectId }, cancellationToken);




        }
    }
}
