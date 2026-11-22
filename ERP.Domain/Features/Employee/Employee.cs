using ERP.Domain.Common;
using ERP.Domain.Features.Department;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

namespace ERP.Domain.Features.Employee
{
    public class Employee:AuditableEntity
    {

        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public string Position { get; private set; }

        public decimal Salary { get; private set; }

        public DateOnly hireDate { get; private set; }



        // for soft delete 
        public bool IsDeleted { get; private set; }



        public Guid DepartmentId { get; private set; }

        public  ERP.Domain.Features.Department.Department? Department { get; private set; }


        private static readonly Regex PhoneRegex =
    new(@"^\+20(10|11|12|15)\d{8}$", RegexOptions.Compiled);

        // for ef core 
        private Employee()
        {
            
        }


        private Employee(Guid id, string firstname,string lastname,string email,string phone,string position,decimal salary,DateOnly hiredate,Guid departmentid)
            :base(id)
        {
            FirstName=firstname;
            LastName = lastname;
            Email = email;
            Phone = phone;
            Position = position;
            Salary = salary;
            hireDate = hiredate;
            DepartmentId = departmentid;
        }

        public static Result<Employee> Create(Guid id, string firstname, string lastname, string email, string phone, string position, decimal salary, DateOnly hiredate,Guid departmentId)
        {
            if(string.IsNullOrWhiteSpace(firstname))
            {
                return EmployeeError.FirstNameRequired;
                 
            }

            if(string.IsNullOrWhiteSpace(lastname))
            {
                return EmployeeError.LastNameRequired;

            }

            if(string.IsNullOrEmpty(email))
            {
                return EmployeeError.EmailRequired;
            }

            if(string.IsNullOrWhiteSpace(phone))
            {
                return EmployeeError.PhoneRequired;
            }

            if(string.IsNullOrWhiteSpace(position))
            {
                return EmployeeError.PositionRequired;
            }

            if(salary<0)
            {
                return EmployeeError.SalaryInvalid;
            }


            if (hiredate == DateOnly.MinValue)
            {
                return EmployeeError.HireDateRequired;
            }

            if (hiredate > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return EmployeeError.InvalidHireDate;
            }

            if(departmentId==Guid.Empty)
            {
                return EmployeeError.DepartmentRequired;
            }


            if ((!PhoneRegex.IsMatch(phone)))
                return EmployeeError.InvalidPhoneNumber;  

            try
            {
                _ = new MailAddress(email);
            }
            catch
            {
                return EmployeeError.InvlaidEmail;
            }

            return new Employee(id,firstname,lastname,email,phone,position,salary,hiredate,departmentId);



        }



        public Result<Updated> Update(
            string? firstname,
            string? lastname,
            string? email,
            string? phone,
            string? position,
            decimal? salary,
            DateOnly? hiredate,
            Guid? departmentId)
        {
            if (firstname is not null)
            {
                if (string.IsNullOrWhiteSpace(firstname))
                    return EmployeeError.FirstNameRequired;

                FirstName = firstname;
            }

            if (lastname is not null)
            {
                if (string.IsNullOrWhiteSpace(lastname))
                    return EmployeeError.LastNameRequired;

                LastName = lastname;
            }

            if (email is not null)
            {
                if (string.IsNullOrWhiteSpace(email))
                    return EmployeeError.EmailRequired;

                if (!MailAddress.TryCreate(email, out _))
                    return EmployeeError.InvlaidEmail;

                Email = email;
            }

            if (phone is not null)
            {
                if (string.IsNullOrWhiteSpace(phone))
                    return EmployeeError.PhoneRequired;

                if (!PhoneRegex.IsMatch(phone))
                    return EmployeeError.InvalidPhoneNumber;

                Phone = phone;
            }

            if (position is not null)
            {
                if (string.IsNullOrWhiteSpace(position))
                    return EmployeeError.PositionRequired;

                Position = position;
            }

            if (salary.HasValue)
            {
                if (salary.Value < 0)
                    return EmployeeError.SalaryInvalid;

                Salary = salary.Value;
            }

            if (hiredate.HasValue)
            {
                if (hiredate.Value > DateOnly.FromDateTime(DateTime.UtcNow))
                    return EmployeeError.InvalidHireDate;

                hireDate = hiredate.Value;
            }

            if (departmentId.HasValue)
            {
                if (departmentId.Value == Guid.Empty)
                    return EmployeeError.DepartmentRequired;

                DepartmentId = departmentId.Value;
            }

            return Result.Result.Updated;
        }


        public void Delete()
        {
            IsDeleted = true;
        }




    }
}
