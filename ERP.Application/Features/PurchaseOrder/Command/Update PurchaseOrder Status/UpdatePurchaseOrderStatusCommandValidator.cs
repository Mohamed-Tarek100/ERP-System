using FluentValidation;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Command.Update_PurchaseOrder_Status
{
    public class UpdatePurchaseOrderStatusCommandValidator:AbstractValidator<UpdatePurchaseOrderStatusCommand>
    {
        public UpdatePurchaseOrderStatusCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Id is required");

            RuleFor(x => x.Status)
          .Must(status =>
              !string.IsNullOrWhiteSpace(status) &&
              Enum.TryParse<ERP.Domain.Features.PurchaseOrder.PurchaseOrderStatus>(
                  status,
                  ignoreCase: true,
                  out var parsed) &&
              Enum.IsDefined(typeof(
                  ERP.Domain.Features.PurchaseOrder.PurchaseOrderStatus), parsed))
          .WithMessage("Invalid purchase order status.");
        }
    }
}
