using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Command.CreateCustomer
{
    public class CreateCustomerCommandValidator:AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerCommandValidator()
        {
            RuleFor(x => x.name)
           .NotEmpty()
           .WithMessage("Name is required");

            RuleFor(x => x.email)
                .NotEmpty()
                .WithMessage("email is required")
                .EmailAddress()
                .WithMessage("email is invalid");

            RuleFor(x => x.phone)
                .NotEmpty()
                .WithMessage("phone is required")
                .Matches(@"^\+20(10|11|12|15)\d{8}$")
                .WithMessage("Phone number must be a valid Egyptian phone number.");

            RuleFor(x => x.address)
                .NotEmpty()
                .WithMessage("address is required");

            RuleFor(x => x.city)
                .NotEmpty()
                .WithMessage("city is required");

            RuleFor(x => x.country)
                .NotEmpty()
                .WithMessage("country is required");

            RuleFor(x => x.taxid)
                .NotEmpty()
                .WithMessage("Tax Id is required");
        }
    }
}
