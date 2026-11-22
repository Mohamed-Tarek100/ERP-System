using ERP.Application.Features.PurchaseOrder.Dto;
using ERP.Domain.Features.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Mapper
{
    public static class PurchaseOrderLineMapper
    {
        public static PurchaseOrderLineDto ToDto(this PurchaseOrderLine entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            return new PurchaseOrderLineDto
            {
                LineNumber = entity.LineNumber,
                Quantity = entity.Quantity,
                UnitCost = entity.UnitCost,
                TotalForLine = entity.Quantity * entity.UnitCost,
                ProductId = entity.ProductId,
                ProductName = entity.Product?.Name ?? string.Empty
                 

            };
        }

        public static List<PurchaseOrderLineDto> ToDtos(this IEnumerable<PurchaseOrderLine> entities)
        {
            ArgumentNullException.ThrowIfNull(entities);

            return [.. entities.Select(x => x.ToDto())];
        }
    }
}
