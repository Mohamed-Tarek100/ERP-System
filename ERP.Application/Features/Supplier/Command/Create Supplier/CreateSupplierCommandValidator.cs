using ERP.Application.Common.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Command.Create_Supplier
{
    public class CreateSupplierCommandValidator:AbstractValidator<CreateSupplierCommand>
    {
        private readonly IPhoneValidator _phoneValidator;

        public CreateSupplierCommandValidator(IPhoneValidator phoneValidator)
        {
            _phoneValidator = phoneValidator;
            RuleFor(x => x.CompanyName)
                .NotEmpty()
                .WithMessage("Company Name Is Required");

            RuleFor(c => c.ContactName)
                .NotEmpty()
                .WithMessage("Contact Name is required");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required from fluent")
                .EmailAddress()
                .WithMessage("Must Be Valid Email");

            RuleFor(x => x.Phone)
             .NotEmpty().WithMessage("Phone is required")
             .Must(BeValidPhone).WithMessage("Phone number is not valid");

            RuleFor(x => x)
                .Must(x => x.CompanyName.Trim().ToUpper() != x.ContactName.Trim().ToUpper())
                .WithMessage("company name must differnat from contact name");
           
        }
        private bool BeValidPhone(string phone)
            => _phoneValidator.IsValid(phone);


    }
}
