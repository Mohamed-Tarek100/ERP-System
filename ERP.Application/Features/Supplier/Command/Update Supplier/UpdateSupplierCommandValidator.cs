using ERP.Application.Common.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Command.Update_Supplier
{
    public class UpdateSupplierCommandValidator:AbstractValidator<UpdateSupplierCommand>
    {
        private readonly IPhoneValidator _phoneValidator;
        public UpdateSupplierCommandValidator(IPhoneValidator phoneValidator)
        {
            _phoneValidator = phoneValidator;
            RuleFor(x => x.Id)
           .NotEmpty();

            RuleFor(x => x.CompanyName)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .When(x => x.CompanyName is not null)
                .WithMessage("Company name cannot be empty.")
               ;

            RuleFor(x => x.ContactName)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .When(x => x.ContactName is not null)
                .WithMessage("Contact name cannot be empty.")
                ;

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                
                .When(x => x.Email is not null);

            RuleFor(x => x.Phone)
     .Cascade(CascadeMode.Stop)
     .NotEmpty()
     .WithMessage("Phone cannot be empty.")
     .Must(BeValidPhone)
     .WithMessage("Phone number is not valid.")
     .When(x => x.Phone is not null);


            RuleFor(x => x.PaymentTermId)
                .NotEmpty()
                .When(x => x.PaymentTermId.HasValue);
        }

        private bool BeValidPhone(string phone)
            => _phoneValidator.IsValid(phone);
    }
}
