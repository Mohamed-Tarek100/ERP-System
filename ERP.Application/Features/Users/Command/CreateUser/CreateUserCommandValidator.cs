using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.CreateUser
{
    public class CreateUserCommandValidator:AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("First Name Can Not Be Empty");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Last Name Can Not Be Empty");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email  Can Not Be Empty")
                .EmailAddress()
                .WithMessage("Invalid Email address");


         //   RuleFor(x => x.Password)
         //       .NotEmpty()
         //       .WithMessage("Password Can Not Be Empty")
         //   .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{9,}$")
         //.WithMessage("Password must be at least 9 characters and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");

            RuleFor(x => x.Roles)
             .Must(x => x.Distinct().Count() == x.Count)
             .WithMessage("You Can Not Add Duplicated Roles")
             .When(x => x.Roles != null);


        }
    }
}
