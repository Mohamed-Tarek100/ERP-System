using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Abstractions.Requests.EmployeeRequest
{

    public sealed record CreateEmployeeRequest(
        string FirstName,
        string LastName,
        string Email,
        string Phone,
        string Position,
        decimal Salary,
        DateOnly HireDate,
        Guid DepartmentId
    );
}
