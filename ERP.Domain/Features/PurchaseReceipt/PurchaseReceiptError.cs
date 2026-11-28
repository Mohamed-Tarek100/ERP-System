using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.PurchaseReceipt
{
    public class PurchaseReceiptError
    {
        public static readonly Error IdRequired =
       Error.Validation("PurchaseReceipt.Id.Required", "Receipt ID is required.");

        public static readonly Error ReceiptNumberRequired =
            Error.Validation("PurchaseReceipt.Number.Required", "Receipt number is required.");

        public static readonly Error PurchaseOrderIdRequired =
            Error.Validation("PurchaseReceipt.PurchaseOrder.Required", "Purchase order is required.");

        public static readonly Error ReceiptDateRequired =
            Error.Validation("PurchaseReceipt.Date.Required", "Receipt date is required.");

        public static readonly Error ReceiptIdRequired =
            Error.Validation("PurchaseReceiptLine.ReceiptId.Required", "Receipt ID is required.");

        public static readonly Error InvalidPurchaseOrderLineNumber =
            Error.Validation("PurchaseReceiptLine.LineNumber.Invalid", "Purchase order line number is invalid.");

        public static readonly Error ProductIdRequired =
            Error.Validation("PurchaseReceiptLine.Product.Required", "Product is required.");

        public static readonly Error InvalidQuantity =
            Error.Validation("PurchaseReceiptLine.Quantity.Invalid", "Received quantity must be greater than zero.");

        public static readonly Error InvalidUnitCost =
            Error.Validation("PurchaseReceiptLine.UnitCost.Invalid", "Unit cost must be greater than zero.");

        public static readonly Error InvalidLine =
            Error.Validation("PurchaseReceiptLine.Invalid", "Receipt line is invalid.");

        public static readonly Error DuplicatePurchaseOrderLine =
            Error.Validation("PurchaseReceiptLine.Duplicate", "A purchase order line cannot be added twice to the same receipt.");

        public static readonly Error CannotModifyConfirmedReceipt =
            Error.Validation("PurchaseReceipt.Confirmed.Modification", "A confirmed receipt cannot be modified.");

        public static readonly Error ReceiptAlreadyConfirmed =
            Error.Validation("PurchaseReceipt.AlreadyConfirmed", "Receipt is already confirmed.");

        public static readonly Error ReceiptMustHaveLines =
            Error.Validation("PurchaseReceipt.Lines.Required", "Receipt must contain at least one line.");
    }
}
