using ERP.Domain.Features.Project.Enums;

namespace ERP.Api.Contracts.Project
{
    public sealed record ProjectCreationRequest(string Name,
        string Description,
        
        DateOnly StartDate,
        DateOnly DueDate,
        ProjectStatus Status = ProjectStatus.Planned);
}
