using ERP.Application.Features.PurchaseOrder.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Mapper
{
    public static class PurchaseOrderMapper
    {

        public static PurchaseOrderDto ToDto(this ERP.Domain.Features.PurchaseOrder.PurchaseOrder entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            return new PurchaseOrderDto
            {
                PurchaseOrderId = entity.Id,
                OrderDate = entity.OrderDate,
                ExcpectedDelivery = entity.ExpectedDelivery,
                TotalAmount = entity.Total,
                SupplierId=entity.SupplierId,
                SupplierName=entity.Supplier.ContactName
                ,
                Status = entity.Status.ToString(),
                Items = entity.Lines.ToDtos()   
            };
        }

        public static List<PurchaseOrderDto> ToDtos(
            this IEnumerable<ERP.Domain.Features.PurchaseOrder.PurchaseOrder> entities)
        {
            ArgumentNullException.ThrowIfNull(entities);

            return [.. entities.Select(x => x.ToDto())];
        }
    }
}
