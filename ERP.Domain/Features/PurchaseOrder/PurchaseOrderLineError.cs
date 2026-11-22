using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.PurchaseOrder
{
    public static class PurchaseOrderLineError
    {
        public static readonly Error PurchasOrderIdRequired = Error.Validation("PurchasOrderId.Required", "PurchasOrderId is Required");
        public static readonly Error ProductIdRequired = Error.Validation("ProductId.Required", "Product Id is Required");
        public static readonly Error InvalidQuantity = Error.Validation("Quantity.invalid", "Quantity is invlalid");
        public static readonly Error InvalidUnitCost = Error.Validation("UnotCost.invalid", "unit cost is invalid");
    }
}
