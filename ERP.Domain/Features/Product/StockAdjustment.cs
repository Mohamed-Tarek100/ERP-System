using ERP.Domain.Common;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Product
{
    public class StockAdjustment:AuditableEntity
    {

        

        public int QuantityChange { get; private set; }

        public int PreviousQuantity { get; private set; }

        public int NewQuantity { get; private set; }

        public string Reason { get; private set; } = null!;


        // navigation 
        public Guid? ProductId { get; private set; }
        public Product? Product { get; private set; } = null!;


        private StockAdjustment()
        {
        }

        private StockAdjustment(Guid id,
            Guid productId,
            int quantityChange,
            int previousQuantity,
            int newQuantity,
            string reason) : base(id)
        {
            ProductId = productId;
            QuantityChange = quantityChange;
            PreviousQuantity = previousQuantity;
            NewQuantity = newQuantity;
            Reason = reason;
        }

        public static Result<StockAdjustment> ChangeStockQuantity(Guid ProductId, int quantityChange,
            int previousQuantity,
            int newQuantity,
            string reason)
        {

            if(ProductId==Guid.Empty)
            {
                return StockAdjustmentError.ProductIdRequired;
            }

            if(string.IsNullOrWhiteSpace(reason))
            {
                return StockAdjustmentError.ReasonRequired;
            }

            
            
           return new StockAdjustment(Guid.NewGuid(), ProductId, quantityChange, previousQuantity, newQuantity, reason);
            
        }


    }
}
