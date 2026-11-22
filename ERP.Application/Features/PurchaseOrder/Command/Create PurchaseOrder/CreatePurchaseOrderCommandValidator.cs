using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Command.Create_PurchaseOrder
{
    public class CreatePurchaseOrderCommandValidator:AbstractValidator<CreatePurchaseOrderCommand>
    {
        public CreatePurchaseOrderCommandValidator()
        {
            RuleFor(x => x.SupplierId)
           .NotEmpty()
           .WithMessage("Supplier is required.");

            RuleFor(x => x.ExpectedDelivery)
                .Must(date =>
                    date >= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage(
                    "Expected delivery cannot be in the past.");

            RuleFor(x => x.Lines)
                .NotEmpty()
                .WithMessage(
                    "Purchase order must contain at least one line.");

            RuleForEach(x => x.Lines)
                .SetValidator(new CreatePurchaseOrderLineValidator());
        }

    }

    public class CreatePurchaseOrderLineValidator
    : AbstractValidator<CreatePurchaseOrderLineCommand>
    {
        public CreatePurchaseOrderLineValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product is required.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than zero.");

            RuleFor(x => x.UnitCost)
                .GreaterThan(0)
                .WithMessage("Unit cost must be greater than zero.");
        }
    }
}
