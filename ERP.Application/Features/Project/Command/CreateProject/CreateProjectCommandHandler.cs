using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Project.Dtos;
using ERP.Domain.Features.Project;
using ERP.Domain.Features.Project.Events;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Project.Command.CreateProject
{
    public class CreateProjectCommandHandler(
        IAppDbContext context,
        ILogger<CreateProjectCommandHandler> logger,
        IIdentityService identityService,
        HybridCache cache,
        IUser user) : IRequestHandler<CreateProjectCommand, Result<ProjectCreationDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<CreateProjectCommandHandler> _logger = logger;
        private readonly IIdentityService _identityService = identityService;
        private readonly HybridCache _cache = cache;
        private readonly IUser _user = user;

        public async Task<Result<ProjectCreationDto>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
        {
            var isNameexist = await _context.Project.AsNoTracking().AnyAsync(x => x.Name == request.Name, cancellationToken);

            if(isNameexist)
            {
                _logger.LogError("Project Name {name} is exist", request.Name);
                return ApplicationErrors.ProjectNameDuplicated;
            }

            var ownerId = string.IsNullOrWhiteSpace(request.OwnerId) ? _user.Id : request.OwnerId;

            var isAuthorized =await  _identityService.IsInRoleAsync(request.OwnerId!, "Admin");
            if(!isAuthorized)
            {
                _logger.LogError("User {id}Is noy authorized", request.OwnerId);
                return ApplicationErrors.UserNotAuhtorized;
            }

            var project = Domain.Features.Project.Project.
                Create(Guid.NewGuid(), request.Name, request.Description, ownerId!, request.StartDate, request.DueDate, request.Status);

            if(project.IsError)
            {
                _logger.LogError("Project Createtion Go Wrong");
                return project.Errors;
            }

            var result = new ProjectCreationDto(request.Name, request.StartDate, request.DueDate);

            await _context.Project.AddAsync(project.Value,cancellationToken);

            project.Value.AddDomainEvent(new ProjectCreated(project.Value.Id,project.Value.Name,project.Value.OwnerId));

            await _context.SaveChangesAsync(cancellationToken);

            await _cache.RemoveByTagAsync("project");

            return result;


        }
    }
}
