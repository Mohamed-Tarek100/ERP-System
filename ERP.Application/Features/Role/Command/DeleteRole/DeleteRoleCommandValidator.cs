using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Command.DeleteRole
{
    public class DeleteRoleCommandValidator:AbstractValidator<DeleteRoleCommand>
    {
        public DeleteRoleCommandValidator()
        {
            RuleFor(x => x.id)
                .NotEmpty()
                .WithMessage("Id Con Not Be Null");
        }
    }
}
