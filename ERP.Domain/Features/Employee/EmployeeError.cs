using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Employee
{
    public static class EmployeeError
    {
        public static readonly Error FirstNameRequired = Error.Validation("FirstName.Required", "First Name Required");
        public static readonly Error LastNameRequired = Error.Validation("LastName.Required", "Last Name Required");
        public static readonly Error EmailRequired = Error.Validation("Email.Required", "Email is  Required");
        public static readonly Error InvlaidEmail = Error.Validation("Email.Invlaid", "This Email is invalid");
        public static readonly Error PhoneRequired = Error.Validation("Phone.Required", "Phone is  Required");
        public static readonly Error SalaryInvalid = Error.Validation("Salary.Invalid", "Salary must be more than 0");
        public static readonly Error InvalidHireDate = Error.Validation("HireDate.invalid", "Hire Date Is not valid !!");
        public static readonly Error PositionRequired = Error.Validation("Position.Required", "Position  Is  Required");
        public static readonly Error HireDateRequired = Error.Validation("HireDate.Required", "Hire Date   Is  Required");
        public static readonly Error DepartmentRequired = Error.Validation("Department.Required", "Department   Is  Required");
        public static readonly Error InvalidPhoneNumber = Error.Validation("Phone Number.Invalid", "Phone Number Must be 11 Number That statrt with 011 or 012 or 010 pr 015 ");
        


    }
}
