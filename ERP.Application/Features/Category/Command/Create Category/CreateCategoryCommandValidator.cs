using ERP.Application.Features.Category.Dto;
using ERP.Domain.Features.Result;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Category.Command.Create_Category
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(x => x.name)
               .NotEmpty()
               .WithMessage("Name is required");
        }
    }
}
