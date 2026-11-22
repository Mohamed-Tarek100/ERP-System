using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Command.CreateRole
{
    public class CreateRoleCommandValidator:AbstractValidator<CreateRoleCommand>
    {
        public CreateRoleCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name Can not Be Null");

            RuleFor(x => x.Permissions)
                .NotEmpty()
                .WithMessage("Can Not Be Null")
                .Must(x => x.Distinct().Count() == x.Count)
                .WithMessage("You cannot Add Duplicated Permissions For Same Role")
                .When(x => x.Permissions != null);


        }
    }
}
