using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Query.Get_Suppliers
{
    public class GetSuppliersCommandValidator:AbstractValidator<GetSuppliersCommand>
    {
        public GetSuppliersCommandValidator()
        {
            RuleFor(x => x.page)
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage("Page must be more than zeroo");
            RuleFor(x => x.pageSize)
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage("Page size must be more than zeroo");
        }
    }
}
