using ERP.Application.Features.Employee.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Mapper
{
    public static class EmployeeMapper
    {
        public static EmployeeDto ToDto(this ERP.Domain.Features.Employee.Employee entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            return new EmployeeDto
            {
                EmployeeId = entity.Id,
                DepartmentId = entity.DepartmentId,
                Phone = entity.Phone,
                Email = entity.Email,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                hireDate = entity.hireDate,
                Position = entity.Position,
                Salary = entity.Salary

            };
        }

        public static List<EmployeeDto>ToDtos(this IEnumerable< ERP.Domain.Features.Employee.Employee>entities)
        {
            return [.. entities.Select(x => x.ToDto())];
        }


    }
}
