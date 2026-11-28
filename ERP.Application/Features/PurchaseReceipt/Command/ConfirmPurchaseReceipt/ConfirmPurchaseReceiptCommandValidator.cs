using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseReceipt.Command.ConfirmPurchaseReceipt
{
    public class ConfirmPurchaseReceiptCommandValidator:AbstractValidator<ConfirmPurchaseReceiptCommand>
    {
        public ConfirmPurchaseReceiptCommandValidator()
        {
            RuleFor(x => x.ReceiptId)
                .NotNull()
                .NotEmpty()
                .WithMessage("Receipt Id Is Required");
        }
    }
}
