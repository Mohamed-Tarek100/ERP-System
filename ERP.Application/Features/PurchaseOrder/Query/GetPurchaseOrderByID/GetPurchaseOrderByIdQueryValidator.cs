using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Query.GetPurchaseOrderByID
{
    public class GetPurchaseOrderByIdQueryValidator:AbstractValidator<GetPurchaseOrderByIdQuery>
    {
        public GetPurchaseOrderByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("id is required");
        }
    }
}
