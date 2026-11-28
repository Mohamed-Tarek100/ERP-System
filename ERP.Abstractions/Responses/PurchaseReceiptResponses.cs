using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Abstractions.Responses
{
    public class PurchaseReceiptResponses
    {
        public Guid  PurchaseOrderId { get; set; }

        public DateTimeOffset ReceiptDate { get; set; }

        //public List<Lines> Lines { get; set; } 



    }

    public class Lines
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
