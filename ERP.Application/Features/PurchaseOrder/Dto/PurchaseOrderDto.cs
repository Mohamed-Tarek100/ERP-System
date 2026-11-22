using ERP.Domain.Features.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Dto
{
    public class PurchaseOrderDto
    {
        public Guid PurchaseOrderId { get; set; }

        public Guid SupplierId { get; set; }

        public string SupplierName { get; set; }

        public DateTimeOffset OrderDate { get; set; }

        public DateOnly ExcpectedDelivery { get; set; }

        public decimal TotalAmount { get; set; }

        public string  Status { get; set; }

        public List<PurchaseOrderLineDto> Items { get; set; } = [];

    }
}
