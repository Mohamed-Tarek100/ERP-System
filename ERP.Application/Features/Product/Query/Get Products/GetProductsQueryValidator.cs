using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Query.Get_Products
{
    public class GetProductsQueryValidator:AbstractValidator<GetProductsQuery>
    {
        public GetProductsQueryValidator()
        {
            RuleFor(x => x.page)
                .NotEmpty()
                .WithMessage("Page required")
                .GreaterThan(0)
                .WithMessage("page must ber more than zerooo");


            RuleFor(x => x.pageSize)
                .NotEmpty()
                .WithMessage("Page required")
                .GreaterThan(0)
                .WithMessage("page must ber more than zerooo");
        }
    }
}
