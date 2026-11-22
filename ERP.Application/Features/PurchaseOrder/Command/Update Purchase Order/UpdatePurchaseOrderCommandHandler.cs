using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.PurchaseOrder;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Command.Update_Purchase_Order
{
    public class UpdatePurchaseOrderCommandHandler(IAppDbContext context,HybridCache cache) : IRequestHandler<UpdatePurchaseOrderCommand, Result<Updated>>
    {
        private readonly IAppDbContext _context = context;
        private readonly HybridCache _cache = cache;

        public async Task<Result<Updated>> Handle(UpdatePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            
            var purchaseOrder = await _context.PurchaseOrder
                .Include(x => x.Lines)
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id,
                    cancellationToken);

            if (purchaseOrder is null)
            {
                return ApplicationErrors.PurchaseOrderNotFound;
            }

            
            if (purchaseOrder.Status != PurchaseOrderStatus.Pending)
            {
                return ApplicationErrors.InvalidStatus;
            }

           
            var supplierExists = await _context.Supplier
                .AnyAsync(
                    x => x.Id == request.SupplierId,
                    cancellationToken);

            if (!supplierExists)
            {
                return ApplicationErrors.SupplierNotFound;
            }

           
            var productIds = request.Lines
                .Select(x => x.ProductId)
                .Distinct()
                .ToList();

            var existingProductIds = await _context.Product
                .Where(x => productIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            if (existingProductIds.Count != productIds.Count)
            {
                return ApplicationErrors.ProductNotFound;
            }

            
            purchaseOrder.UpdateDetails(
                request.SupplierId,
                request.ExpectedDelivery);

            
            var newLines = new List<PurchaseOrderLine>();

            int linenumber = 1;
            foreach (var lineRequest in request.Lines)
            {
                var lineResult = PurchaseOrderLine.Create(
                    purchaseOrder.Id,
                    linenumber,
                    lineRequest.Quantity,
                    lineRequest.UnitCost,
                    lineRequest.ProductId);

                if (lineResult.IsError)
                {
                    return lineResult.Errors;
                }

                newLines.Add(lineResult.Value);
                linenumber++;
            }

            
            purchaseOrder.ReplaceLines(newLines);

           
            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("purchaseorder");

            return Result.Updated;
        }
    }
}
