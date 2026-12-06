using ERP.Application.Features.Project.Dtos;
using ERP.Domain.Features.Project.Enums;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Project.Command.CreateProject
{
    public sealed record CreateProjectCommand(string Name, string Description, string? OwnerId, DateOnly StartDate, DateOnly DueDate, ProjectStatus Status) : IRequest<Result<ProjectCreationDto>>;
    
}
