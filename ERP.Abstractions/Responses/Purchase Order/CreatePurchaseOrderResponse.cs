using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Abstractions.Responses.Purchase_Order
{
    public sealed class CreatePurchaseOrderResponse
    {
        public Guid PurchaseOrderId { get; init; }
        public DateTimeOffset OrderDate { get; init; }
        public DateOnly ExpectedDelivery { get; init; }
        public decimal TotalAmount { get; init; }
        public string Status { get; init; } = string.Empty;
    }

    
}
