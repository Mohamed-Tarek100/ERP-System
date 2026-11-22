using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.Update_Product
{
    public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Sku,
    Guid? CategoryId,
    decimal UnitPrice,
    decimal CostPrice,
    int ReorderLevel
) : IRequest<Result<Updated>>;
}
