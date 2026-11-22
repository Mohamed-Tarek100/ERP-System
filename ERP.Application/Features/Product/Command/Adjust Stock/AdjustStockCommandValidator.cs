using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.Adjust_Stock
{
    public class AdjustStockCommandValidator:AbstractValidator<AdjustStockCommand>
    {
        public AdjustStockCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Id is required");

            RuleFor(x => x.reoson)
                .NotEmpty()
                .WithMessage("Reason is required");
        }
    }
}
