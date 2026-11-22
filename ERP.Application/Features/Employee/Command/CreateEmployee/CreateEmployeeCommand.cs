using ERP.Application.Features.Employee.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Command.CreateEmployee
{
    public sealed record CreateEmployeeCommand(
        string FirstName,
        string LastName,
        string Email,
        string Phone,
        string Position,
        decimal Salary,
        DateOnly HireDate,
        Guid DepartmentId) : IRequest<Result<EmployeeDto>>;
    
}
