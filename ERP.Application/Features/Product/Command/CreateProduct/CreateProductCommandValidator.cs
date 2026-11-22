using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.CreateProduct
{
    public class CreateProductCommandValidator:AbstractValidator<CreateProductcommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required");

            RuleFor(x => x.Sku)
                .NotEmpty()
                .WithMessage("Sku is required");

            RuleFor(x => x.CostPrice)
                .NotEmpty()
                .WithMessage("Cost Price Is required");

            RuleFor(x=>x.unitPrice)
                .NotEmpty()
                .WithMessage("Unit Price Is required");

            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("Category Id is required");

            RuleFor(x => x.stockQuantity)
                .NotEmpty()
                .WithMessage("Stock Quantity Is Required");

            RuleFor(x=>x.reorderLevel)
                .NotEmpty()
                .WithMessage("Reorder Level Is Required");



        }
    }
}
