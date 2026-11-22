using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Query.Get_Supplier_ById
{
    public class GetSupplierByIdQueryValidator:AbstractValidator<GetSupplierByIdQuery>
    {
        public GetSupplierByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("id is required");
        }
    }
}
