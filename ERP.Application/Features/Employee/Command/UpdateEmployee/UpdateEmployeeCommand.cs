using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Command.UpdateEmployee
{
    public sealed record UpdateEmployeeCommand(
        Guid id,
        string? FirstName,
        string? LastName,
        string? Email,
        string? Phone,
        string? Position,
        decimal? Salary,
        DateOnly? HireDate,
        Guid? DepartmentId) : IRequest<Result<Updated>>;
    
}
