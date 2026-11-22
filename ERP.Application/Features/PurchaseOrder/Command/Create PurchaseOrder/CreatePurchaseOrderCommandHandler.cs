using ERP.Abstractions.Responses.Purchase_Order;
using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.PurchaseOrder.Dto;
using ERP.Application.Features.PurchaseOrder.Mapper;
using ERP.Domain.Features.PurchaseOrder;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Command.Create_PurchaseOrder
{
    public class CreatePurchaseOrderCommandHandler(
        IAppDbContext context,
        HybridCache cache,
        ILogger<CreatePurchaseOrderCommandHandler> logger,
        IPurchaseOrderEmailScheduler purchaseOrderEmailScheduler) : IRequestHandler<CreatePurchaseOrderCommand, Result<CreatePurchaseOrderResponse>>
    {
        private readonly IAppDbContext _context = context;
        private readonly HybridCache _cache = cache;
        private readonly ILogger<CreatePurchaseOrderCommandHandler> _logger = logger;
        private readonly IPurchaseOrderEmailScheduler _purchaseOrderEmailScheduler = purchaseOrderEmailScheduler;

        public async Task<Result<CreatePurchaseOrderResponse>> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            var isSupplierExist = await _context.Supplier
                .Where(x => !x.IsDeleted)
                .AnyAsync(x => x.Id == request.SupplierId, cancellationToken);

            if(!isSupplierExist)
            {
                _logger.LogWarning("Supplier_{SupplierId} not found", request.SupplierId);
                return ApplicationErrors.SupplierNotFound;
            }

            var productIds = request.Lines.Select(x => x.ProductId).ToList();

            var exsitngProductId = await _context.Product
                .Where(x => productIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            if(exsitngProductId.Count!=productIds.Count)
            {
                _logger.LogWarning("Product no found");
                return ApplicationErrors.ProductNotFound;
            }

            var orderDate = DateTimeOffset.UtcNow;

            var purchaseOrderId = Guid.NewGuid();

            var purchaseOrderResult = ERP.Domain.Features.PurchaseOrder.PurchaseOrder
                .Create(purchaseOrderId, orderDate, request.ExpectedDelivery, PurchaseOrderStatus.Pending, request.SupplierId);

            if(purchaseOrderResult.IsError)
            {
                _logger.LogError("Create Purchase Order Go Wrong");

                return purchaseOrderResult.Errors;

            }
            var purchaseOrder = purchaseOrderResult.Value;
            int linenumber = 1;
            foreach (var lineRequest in request.Lines)
            {
                var lineResult = PurchaseOrderLine.Create(
                    purchaseOrderId,
                    linenumber,
                    lineRequest.Quantity,
                    lineRequest.UnitCost,
                    lineRequest.ProductId);

                if (lineResult.IsError)
                {
                    return lineResult.Errors;
                }

                purchaseOrder.AddLine(lineResult.Value);
                linenumber++;
            }


            await _context.PurchaseOrder.AddAsync(purchaseOrder);
          
            await _context.SaveChangesAsync(cancellationToken);

            await _cache.RemoveByTagAsync("purchaseorder");

            try
            {
                _purchaseOrderEmailScheduler.Enqueue(purchaseOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enqueue email job for PurchaseOrder_{Id}", purchaseOrderId);
            }


            _logger.LogInformation("Purchase Order Created Successfully with id {id}", purchaseOrderId);



            return new CreatePurchaseOrderResponse
            {
                PurchaseOrderId = purchaseOrderId,
                Status = purchaseOrder.Status.ToString(),
                ExpectedDelivery = purchaseOrder.ExpectedDelivery,
                OrderDate = purchaseOrder.OrderDate,
                TotalAmount = purchaseOrder.Total

            };



        }
    }
}
