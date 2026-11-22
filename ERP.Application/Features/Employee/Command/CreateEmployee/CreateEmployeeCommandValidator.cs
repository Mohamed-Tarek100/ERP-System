using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Command.CreateEmployee
{
    public class CreateEmployeeCommandValidator:AbstractValidator<CreateEmployeeCommand>
    {
        public CreateEmployeeCommandValidator()
        {
            RuleFor(x => x.FirstName)
           .NotEmpty()
           .WithMessage("First name is required");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("last name is required");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required")
                .EmailAddress()
                .WithMessage("email must be in email format");

            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("Phone is required")
                .Matches(@"^\+20(10|11|12|15)\d{8}$")
            .WithMessage("Phone number must be a valid Egyptian phone number."); ;

            RuleFor(x => x.Position)
                .NotEmpty()
                .WithMessage("postion is required");

            RuleFor(x => x.Salary)
                .NotEmpty()
                .WithMessage("salary is required")
                .GreaterThan(0)
                .WithMessage("salary must be more than 0");

            RuleFor(x => x.HireDate)
                .NotEmpty()
                .WithMessage("Hire Date is required")
                 .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
    .WithMessage("Hire date cannot be in the future."); ;

            RuleFor(x => x.DepartmentId)
                .NotEmpty()
                .WithMessage("department id is required");
        }
    }
}
