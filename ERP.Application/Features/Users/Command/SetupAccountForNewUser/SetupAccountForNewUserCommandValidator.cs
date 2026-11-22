using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.SetupAccountForNewUser
{
   public class SetupAccountForNewUserCommandValidator :AbstractValidator<SetupAccountForNewUserCommand>
    {
        public SetupAccountForNewUserCommandValidator()
        {
            RuleFor(x => x.email)
               .NotEmpty()
               .WithMessage("Email Is Required")
               .EmailAddress()
               .WithMessage("invalid email input");

            RuleFor(x=>x.password)
                .NotEmpty()
                .WithMessage("Password Is Required")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{9,}$")
         .WithMessage("Password must be at least 9 characters and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");

            RuleFor(x => x.code)
                .NotEmpty()
                .WithMessage("Code Is Required");
        }
    }
}
