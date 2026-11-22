using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Command.UpdateCustomer
{
    public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
    {
                public UpdateCustomerCommandValidator()
            {
                RuleFor(x => x.Id)
                    .NotEmpty();

                RuleFor(x => x.Name)
                    .NotEmpty()
                   
                    .When(x => x.Name is not null);

                RuleFor(x => x.Email)
                    .EmailAddress()
                    
                    .When(x => !string.IsNullOrWhiteSpace(x.Email));

                RuleFor(x => x.Phone)
                    .Matches(@"^\+20(10|11|12|15)\d{8}$")
                    .When(x => !string.IsNullOrWhiteSpace(x.Phone));

             
            }
        }
    
}