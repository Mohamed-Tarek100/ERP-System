using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Department.Dto
{
    public class DepartmentDto
    {
        public Guid DepartmentId { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}
