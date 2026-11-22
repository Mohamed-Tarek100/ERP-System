using ERP.Domain.Features.Product;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.Adjust_Stock
{
    public sealed record AdjustStockCommand(Guid Id, int QuantityCahnge, string reoson) : IRequest<Result<Updated>>;
    
}
