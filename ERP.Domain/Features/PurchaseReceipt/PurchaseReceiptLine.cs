using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.PurchaseReceipt
{
    public class PurchaseReceiptLine
    {

        public Guid ReceiptId { get; private set; }

        
        public int PurchaseOrderLineNumber { get; private set; }

        public Guid ProductId { get; private set; }

        public int QuantityReceived { get; private set; }

       
        public decimal UnitCost { get; private set; }

        public decimal LineTotal => QuantityReceived * UnitCost;


        private PurchaseReceiptLine()
        {
            
        }

        private PurchaseReceiptLine(Guid receiptId,int purchaseOrderLineNumber,Guid productId,int quantityReceived,decimal unitCost)
        {
            ReceiptId = receiptId;
            PurchaseOrderLineNumber = purchaseOrderLineNumber;
            ProductId = productId;
            QuantityReceived = quantityReceived;
            UnitCost = unitCost;
        }

        public static Result<PurchaseReceiptLine> Create(Guid receiptId, int purchaseOrderLineNumber, Guid productId, int quantityReceived, decimal unitCost)
        {
            if (receiptId == Guid.Empty)
                return PurchaseReceiptError.ReceiptIdRequired;

            if (purchaseOrderLineNumber <= 0)
                return PurchaseReceiptError.InvalidPurchaseOrderLineNumber;

            if (productId == Guid.Empty)
                return PurchaseReceiptError.ProductIdRequired;

            if (quantityReceived <= 0)
                return PurchaseReceiptError.InvalidQuantity;

            if (unitCost <= 0)
                return PurchaseReceiptError.InvalidUnitCost;

            return new PurchaseReceiptLine(
                receiptId,
                purchaseOrderLineNumber,
                productId,
                quantityReceived,
                unitCost);
        }

    }
}
