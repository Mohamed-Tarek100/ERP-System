using ERP.Application.Features.PeymentTerm.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PeymentTerm.Command.CreatePaymentTerm
{
    public sealed record CreatePaymentTermCommand(
    string Name,
    int DueDays,
    int? DiscountDays,
    decimal? DiscountPercent
) : IRequest<Result<PaymentTermDto>>;
}
