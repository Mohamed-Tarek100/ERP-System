using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.ForgetPassword
{
    public class ForgetPasswordCommandValidator:AbstractValidator<ForgetPasswordCommand>
    {
        public ForgetPasswordCommandValidator()
        {
            RuleFor(x => x.email)
                .NotEmpty()
                .WithMessage("Can not be null")
                .EmailAddress()
                .WithMessage("Invalid Email");
        }
    }
}
