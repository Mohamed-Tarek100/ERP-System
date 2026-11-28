using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseReceipt.Command.CreatePurchaseReceipt
{
    public class CreatePurchaseRecepitCommandValidator : AbstractValidator<CreatePurchaseReceiptCommand>
    {
        public CreatePurchaseRecepitCommandValidator()
        {
            RuleFor(x => x.PurchaseOrderId)
            .NotEmpty()
            .WithMessage("Purchase order is required.");

            RuleFor(x => x.ReceiptLines)
                .NotEmpty()
                .WithMessage("Receipt must contain at least one line.");

            RuleForEach(x => x.ReceiptLines)
                .SetValidator(new CreatePurchaseReceiptLineValidator());

            RuleFor(x => x.ReceiptLines)
                .Must(lines => lines == null ||
                    lines.Select(x => x.ProductId).Distinct().Count() == lines.Count)
                .WithMessage("Duplicate products are not allowed.");

            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage("Notes cannot exceed 500 characters.");
        }
    }

    public class CreatePurchaseReceiptLineValidator : AbstractValidator<CreateReceiptLineCommand>
    {
        public CreatePurchaseReceiptLineValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product is required.");

            RuleFor(x => x.ReceivedQuantity)
                .GreaterThan(0)
                .WithMessage("Received quantity must be greater than zero.");
        }

    }
}
