using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Category.Query.Get_Categories
{
    public class GetCategoriesQueryValidator:AbstractValidator<GetCategoriesQuery>
    {
        public GetCategoriesQueryValidator()
        {
            RuleFor(x => x.page)
                .NotEmpty()
                .WithMessage("page is required")
                .GreaterThan(0)
                .WithMessage("page must be more tahn zerooo");
            RuleFor(x => x.pageSize)
                .NotEmpty()
                .WithMessage("page size is required")
                .GreaterThan(0)
                .WithMessage("page size  must be more tahn zerooo");
        }
    }
}
