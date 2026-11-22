using ERP.Domain.Common;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.PurchaseOrder
{
    public class PurchaseOrderLine
    {
        public Guid PurchaseOrderId { get; private set; }

        public int Quantity { get; private set; }

        public decimal UnitCost { get; private set; }

        public decimal LineTotal => Quantity * UnitCost;
        public int LineNumber { get; }

        public Guid ProductId { get; private set; }   
        public ERP.Domain.Features.Product. Product Product { get; private set; }

        private PurchaseOrderLine()
        {
            
        }


        private PurchaseOrderLine(Guid purchaseorderid,int linenumber,int quantity,decimal unitcost,Guid productid)
        {
            PurchaseOrderId= purchaseorderid;
            Quantity= quantity;
            UnitCost= unitcost;
            ProductId= productid;
            LineNumber = linenumber;
        }


        public static Result<PurchaseOrderLine>Create(Guid purchaseorderid, int linenumber,int quantity, decimal unitcost, Guid productid)
        {
            if(purchaseorderid==Guid.Empty)
            {
                return PurchaseOrderLineError.PurchasOrderIdRequired;
            }

            if(quantity<=0)
            {
                return PurchaseOrderLineError.InvalidQuantity;
            }

            if(unitcost<=0)
            {
                return PurchaseOrderLineError.InvalidUnitCost;
            }

            if(productid==Guid.Empty)
            {
                return PurchaseOrderLineError.ProductIdRequired;
            }

            return new PurchaseOrderLine(purchaseorderid,linenumber, quantity, unitcost, productid);

        }

    }
}
