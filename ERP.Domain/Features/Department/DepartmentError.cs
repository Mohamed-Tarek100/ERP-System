using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Department
{
    public static class DepartmentError
    {
        public static readonly Error NameRequired = Error.Validation("Department.Name.Required", "Name Is Required");
    }
}
