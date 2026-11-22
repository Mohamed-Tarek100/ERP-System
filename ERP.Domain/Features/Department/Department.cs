using ERP.Domain.Common;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Department
{
    public class Department:AuditableEntity
    {
        public string Name { get; private set; }


        public ICollection<ERP.Domain.Features.Employee.Employee> Employees { get; private set; } = []; 

        private Department()
        {
            
        }

        private Department(Guid Id,string name):base(Id)
        {
            Name = name;
        }

        public static Result<Department>Create(Guid id, string name)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                return DepartmentError.NameRequired;
            }

            return new Department(id, name);
        }


    }
}
