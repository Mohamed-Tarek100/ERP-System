using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.ChangePassword
{
    public class ChangePasswordCommandValidator:AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(x => x.oldPassword)
                .NotEmpty()
                .WithMessage("Can not Be Empty");
            RuleFor(x => x.newPassword)
                .NotEmpty()
                .WithMessage("Cant Not Be Null")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{9,}$")
         .WithMessage("Password must be at least 9 characters and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.")
         .NotEqual(x => x.oldPassword);


        }
    }
}
