using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Dto
{
    public class PurchaseOrderLineDto
    {
        public int LineNumber { get; set; }

        public int Quantity { get; set; }

        public decimal UnitCost { get; set; }

        public decimal TotalForLine { get; set; }

        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
    }
}
