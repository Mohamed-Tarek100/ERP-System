using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Command.DeleteEmployee
{
    public class DeleteEmployeeCommandValidator:AbstractValidator<DeleteEmployeeCommand>
    {
        public DeleteEmployeeCommandValidator()
        {
            RuleFor(x => x.id)
                .NotEmpty()
                .WithMessage("Id is required");
        }
    }
}
