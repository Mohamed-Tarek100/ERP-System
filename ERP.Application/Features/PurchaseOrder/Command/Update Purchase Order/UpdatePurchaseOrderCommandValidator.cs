using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Command.Update_Purchase_Order
{
    public class UpdatePurchaseOrderCommandValidator:AbstractValidator<UpdatePurchaseOrderCommand>
    {
        public UpdatePurchaseOrderCommandValidator()
        {
            RuleFor(x => x.Id)
           .NotEmpty();

            RuleFor(x => x.SupplierId)
                .NotEmpty()
                .WithMessage("Supplier is required.");

            RuleFor(x => x.ExpectedDelivery)
                .Must(date => date >= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Expected delivery cannot be in the past.");

            RuleFor(x => x.Lines)
                .NotNull()
                .NotEmpty()
                .WithMessage("Purchase order must contain at least one line.");

            RuleForEach(x => x.Lines)
                .ChildRules(line =>
                {
                    line.RuleFor(x => x.ProductId)
                        .NotEmpty();

                    line.RuleFor(x => x.Quantity)
                        .GreaterThan(0);

                    line.RuleFor(x => x.UnitCost)
                        .GreaterThan(0);
                });
        }
    }
}
