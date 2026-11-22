using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PeymentTerm.Command.DeactivePaymentTerm
{
    public class DeactivePaymentTermCommandValidator:AbstractValidator<DeactivePaymentTermCommand>
    {
        public DeactivePaymentTermCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("id is required");
        }
    }
}
