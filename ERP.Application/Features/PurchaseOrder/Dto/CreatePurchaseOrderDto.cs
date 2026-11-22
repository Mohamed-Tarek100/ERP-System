using ERP.Domain.Features.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Dto
{
    public class CreatePurchaseOrderDto
    {
        public Guid PurchaseOrderId { get; set; }
        public DateTimeOffset OrderDate { get; set; }
        public DateOnly ExcpectedDelivery { get; set; }
        public decimal TotalAmount { get; set; }
        public PurchaseOrderStatus Status { get; set; }
    }
}
