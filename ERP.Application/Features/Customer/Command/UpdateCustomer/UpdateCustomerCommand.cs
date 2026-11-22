using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Command.UpdateCustomer
{
    public sealed record UpdateCustomerCommand(
    Guid Id,
    string? Name,
    string? Email,
    string? Phone,
    string? Address,
    string? City,
    string? Country,
    string? TaxId
) : IRequest<Result<Updated>>;
}
