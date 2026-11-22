using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Abstractions.Requests.ProductRequest
{
    public sealed record UpdateProductRequest(
    string Name,
    string Sku,
    Guid? CategoryId,
    decimal UnitPrice,
    decimal CostPrice,
    int ReorderLevel
);
}
