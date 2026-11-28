using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.PurchaseOrder
{
    public class PurchaseOrderError
    {
        public static readonly Error IdRequired = Error.Validation("Id.Required", "Id is  Required");

        public static readonly Error OrderDateRequired =
          Error.Validation("PurchaseOrder.OrderDate.Required", "Order date is required.");

        public static readonly Error ExpectedDeliveryRequired =
            Error.Validation("PurchaseOrder.ExpectedDelivery.Required", "Expected delivery date is required.");

        public static readonly Error ExpectedDeliveryBeforeOrderDate =
            Error.Validation("PurchaseOrder.ExpectedDelivery.BeforeOrderDate",
                "Expected delivery date cannot be before order date.");

        public static readonly Error InvalidStatus =
            Error.Validation("PurchaseOrder.Status.Invalid", "Invalid purchase order status.");

        public static readonly Error TotalAmountCannotBeNegative =
            Error.Validation("PurchaseOrder.TotalAmount.CannotBeNegative",
                "Total amount cannot be negative.");

        public static readonly Error SupplierIdRequired =
            Error.Validation("PurchaseOrder.SupplierId.Required", "Supplier is required.");

       
        public static readonly Error NotFound =
            Error.NotFound("PurchaseOrder.NotFound", "Purchase order was not found.");

        public static readonly Error CannotCancelCompleted =
            Error.Validation("PurchaseOrder.Cancel.Completed",
                "Cannot cancel a completed purchase order.");

        public static readonly Error CannotApproveCancelled =
            Error.Validation("PurchaseOrder.Approve.Cancelled",
                "Cannot approve a cancelled purchase order.");

        public static readonly Error NoLinesToSubmit =
            Error.Validation("PurchaseOrder.Submit.NoLines",
                "Purchase order must have at least one line before submitting.");
        public static readonly Error PurchaseOrderCancelled =
            Error.Conflict("PurchaseOrder.Cancelled",
                "Purchase Order already Cancelled.");
        public static readonly Error OverReceiving =
            Error.Validation("PurchaseOrder.Over receiving",
                "Purchase Order Receipt is Over Receiving Of Products .");
    }
}
