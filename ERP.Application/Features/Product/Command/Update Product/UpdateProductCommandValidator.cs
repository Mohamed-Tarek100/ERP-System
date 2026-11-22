using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.Update_Product
{
    public sealed class UpdateProductCommandValidator
    : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("id is required");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("name is required")
               ;

            RuleFor(x => x.Sku)
                .NotEmpty()
                .WithMessage("Sku is required");

            RuleFor(x => x.UnitPrice)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.CostPrice)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.ReorderLevel)
                .GreaterThanOrEqualTo(0);
        }
    }
}
