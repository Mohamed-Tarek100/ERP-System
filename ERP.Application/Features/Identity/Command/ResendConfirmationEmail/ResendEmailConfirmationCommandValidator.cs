using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.ResendConfirmationEmail
{
    public class ResendEmailConfirmationCommandValidator:AbstractValidator<ResendConfirmatiomEmailCommand>
    {
        public ResendEmailConfirmationCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Cant not Be Empty");
        }
    }
}
