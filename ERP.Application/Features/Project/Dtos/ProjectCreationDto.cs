using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Project.Dtos
{
    public record ProjectCreationDto(string Name, DateOnly Start, DateOnly Due);
    
}
