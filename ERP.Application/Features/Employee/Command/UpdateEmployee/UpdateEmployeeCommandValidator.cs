using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Command.UpdateEmployee
{
    public class UpdateEmployeeCommandValidator:AbstractValidator<UpdateEmployeeCommand>
    {
        public UpdateEmployeeCommandValidator()
        {
            RuleFor(x => x.id)
                .NotEmpty()
                .WithMessage("Id is required");

            RuleFor(x => x.FirstName)
           .MaximumLength(100)
           .When(x => x.FirstName is not null);

            RuleFor(x => x.LastName)
                .MaximumLength(100)
                .When(x => x.LastName is not null);

            RuleFor(x => x.Email)
                .EmailAddress()
                .When(x => x.Email is not null);

            RuleFor(x => x.Phone)
                .Matches(@"^\+20(10|11|12|15)\d{8}$")
                .When(x => x.Phone is not null);

            RuleFor(x => x.Salary)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Salary.HasValue);

            RuleFor(x => x.HireDate)
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
                .When(x => x.HireDate.HasValue);

            RuleFor(x => x.DepartmentId)
                .NotEmpty()
                .When(x => x.DepartmentId.HasValue);
        }
    }
}
