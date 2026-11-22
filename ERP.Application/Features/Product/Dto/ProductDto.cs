using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Dto
{
    public record ProductDto
    {
        public Guid Id { get; init; }
        public string Name { get; init ; }
        public string Sku { get; init ; }

        public Guid? CategoryId { get; init; }

        public decimal UnitPrice { get; init; }
        public decimal CostPrice { get; init; }

        public int StockQuantity { get; init; }
        public int ReorderLevel { get; init; }





    }
}
