using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Command.UpdateRole
{
    public class UpdateRoleCommandValidator:AbstractValidator<UpdateRoleCommand>
    {
        public UpdateRoleCommandValidator()
        {
            RuleFor(x => x.id)
                .NotEmpty()
                .WithMessage("Id Can Not Be Null");
        }
    }
}
