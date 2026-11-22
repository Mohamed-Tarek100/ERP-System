using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PeymentTerm.Command.CreatePaymentTerm
{
    public class CreatePaymentTermCommandValidator:AbstractValidator<CreatePaymentTermCommand>
    {
        public CreatePaymentTermCommandValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("name is required");

            RuleFor(x => x.DueDays)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Due Days Must be grater than zeroo");

            RuleFor(x => x.DiscountDays)
                .GreaterThanOrEqualTo(0)
                .When(x => x.DiscountDays.HasValue)
                .WithMessage("Discount Days Must be more than zeroo");
               

            RuleFor(x => x.DiscountPercent)
                .GreaterThan(0)
                .LessThan(100)
                .When(x => x.DiscountPercent.HasValue)
                .WithMessage("Must be more than zeroo and less than 100");

            RuleFor(x => x)
                .Must(x =>
                    x.DiscountDays.HasValue ==
                    x.DiscountPercent.HasValue)
                .WithMessage(
                    "DiscountDays and DiscountPercent must be provided together.");

            RuleFor(x => x)
                .Must(x =>
                    !x.DiscountDays.HasValue ||
                    x.DiscountDays.Value <= x.DueDays)
                .WithMessage(
                    "DiscountDays cannot exceed DueDays.");
        }
    }
}
