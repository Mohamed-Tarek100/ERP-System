using ERP.Domain.Common;
using ERP.Domain.Features.PurchaseOrder;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Product
{
    public class Product : AuditableEntity
    {

        public string Name { get; private set; }
        public string Sku { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal CostPrice { get; private set; }
        public int StockQuantity { get; private set; }
        public int ReorderLevel { get; private set; }

        // soft delete 

        public bool IsDeleted { get; private set; } = false;

        // navigation for category
        public Guid? CategoryId { get; private set; }
        public ERP.Domain.Features.Category.Category? Category { get; private set; }

        //navigation for Adjustment Stock

        private readonly List<StockAdjustment> _stockAdjustments = [];

        public IReadOnlyCollection<StockAdjustment> StockAdjustments
            => _stockAdjustments.AsReadOnly();


        


        private Product()
        {

        }


        private Product(Guid id, string name, string sku, Guid categoryid, decimal unitprice, decimal costprice, int stocklevel, int reorderlevel) : base(id)
        {
            Name = name;
            Sku = sku;
            CategoryId = categoryid;
            UnitPrice = unitprice;
            CostPrice = costprice;
            StockQuantity = stocklevel;
            ReorderLevel = reorderlevel;
        }

        public static Result<Product> Create(Guid id, string name, string sku, Guid categoryid, decimal unitprice, decimal costprice, int stocklevel, int reorderlevel)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return ProductError.NameRequired;
            }

            if (string.IsNullOrWhiteSpace(sku))
            {
                return ProductError.SkuRequired;
            }

            if (unitprice < 0)
            {
                return ProductError.InvalidInput;
            }
            if (costprice < 0)
            {
                return ProductError.InvalidInput;
            }
            if (stocklevel < 0)
            {
                return ProductError.InvalidInput;
            }
            if (reorderlevel < 0)
            {
                return ProductError.InvalidInput;
            }

            return new Product(id, name, sku, categoryid, unitprice, costprice, stocklevel, reorderlevel);

        }
        public Result<Updated> Update(
  string name,
  string sku,
  Guid? categoryId,
  decimal unitPrice,
  decimal costPrice,
  int reorderLevel)
        {
            if (string.IsNullOrWhiteSpace(name))
                return ProductError.NameRequired;

            if (string.IsNullOrWhiteSpace(sku))
                return ProductError.SkuRequired;

            if (unitPrice < 0 || costPrice < 0 ||
                reorderLevel < 0)
                return ProductError.InvalidInput;

            Name = name.Trim();
            Sku = sku.Trim();
            CategoryId = categoryId;
            UnitPrice = unitPrice;
            CostPrice = costPrice;
            ReorderLevel = reorderLevel;

            return Result.Result.Updated;
        }


        public Result<Updated> AdjustStock(int quantityChange)
        {
            var newQuantity = StockQuantity + quantityChange;

            if (newQuantity < 0)
            {
                return StockAdjustmentError.InsufficientStock;
            }

            StockQuantity = newQuantity;

            return Result.Result.Updated;
        }

        public void Delete()
        {
            IsDeleted=true;
        }
    }

} 

  
