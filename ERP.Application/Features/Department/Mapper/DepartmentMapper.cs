using ERP.Application.Features.Department.Dto;
using ERP.Domain.Features.Department;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Department.Mapper
{
    public static class DepartmentMapper
    {
        public static DepartmentDto ToDto(this ERP.Domain.Features.Department. Department entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            return new DepartmentDto
            {
                DepartmentId = entity.Id,
                Name=entity.Name
               
            };
        }

        public static List<DepartmentDto> ToDtos (this IEnumerable<ERP.Domain.Features.Department.Department>entities)
        {
            return [.. entities.Select(x => x.ToDto())];
        }

    }
}
