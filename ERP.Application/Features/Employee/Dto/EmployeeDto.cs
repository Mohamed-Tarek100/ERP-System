using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Dto
{
    public class EmployeeDto
    {
        public Guid EmployeeId { get; set; }

        public Guid DepartmentId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get;  set; }
        public string Email { get;  set; }
        public string Phone { get;  set; }
        public string Position { get; set; }

        public decimal Salary { get;  set; }

        public DateOnly hireDate { get; set; }

    }
}
