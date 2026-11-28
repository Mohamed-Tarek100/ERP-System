using ERP.Abstractions.Responses;
using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.PeymentTerm.Command.CreatePaymentTerm;
using ERP.Domain.Features.PurchaseOrder;
using ERP.Domain.Features.PurchaseReceipt;
using ERP.Domain.Features.PurchaseReceipt.Enums;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseReceipt.Command.CreatePurchaseReceipt
{
    public class CreatePurchaseReceiptCommandHandler(
        IAppDbContext context,
        ILogger<CreatePaymentTermCommandHandler> logger,
        HybridCache hybridCache) : IRequestHandler<CreatePurchaseReceiptCommand, Result<PurchaseReceiptResponses>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<CreatePaymentTermCommandHandler> _logger = logger;
        private readonly HybridCache _hybridCache = hybridCache;

        public async Task<Result<PurchaseReceiptResponses>> Handle(CreatePurchaseReceiptCommand request, CancellationToken cancellationToken)
        {

            if(request.ReceiptLines.Count<=0||request.ReceiptLines is null)
            {
                return ApplicationErrors.ReceiptMustHaveLines;
            }

            if(request.ReceiptLines.Any(x=>x.ReceivedQuantity<=0))
            {
                return ApplicationErrors.InvalidQuantity;
            }

            if(request.ReceiptLines.GroupBy(x=>x.ProductId).Any(g=>g.Count()>1))
            {
                return ApplicationErrors.ProductDuplicatedInRequest;
            }

            var purchaseOrder =await _context.PurchaseOrder.AsNoTracking()
                .Include(x => x.Lines)
                .FirstOrDefaultAsync(x => x.Id == request.PurchaseOrderId, cancellationToken);

            if(purchaseOrder is null)
            {
                _logger.LogError("Purchase Order {id} not found", request.PurchaseOrderId);
                return ApplicationErrors.PurchaseOrderNotFound;
            }

            if(purchaseOrder.Status!=PurchaseOrderStatus.Pending)
            {
                return ApplicationErrors.PurchaseOrderNotAvailableForReceiving;
            }

            var OrderLinesByProduct = purchaseOrder.Lines.GroupBy(x => x.ProductId).ToDictionary(g => g.Key, g => g.ToList());

            var matchedLines = new List<MatchedLine>(request.ReceiptLines.Count);

            foreach(var RequestLine in request.ReceiptLines)
            {
                if (!OrderLinesByProduct.TryGetValue(RequestLine.ProductId, out var currentPOLine))
                {
                    return ApplicationErrors.PurchaseOrderLineNotFound;
                }
                if(currentPOLine!.Count>1)
                {
                    return ApplicationErrors.ProductDuplicatedInPurchaseOrder;
                }

                matchedLines.Add(new MatchedLine(currentPOLine[0], RequestLine));
            }

            var receivedQuantities = await _context.PurchaseReceipt
                          .Where(x => x.PurchaseOrderId == request.PurchaseOrderId && x.Status == PurchaseReceiptStatus.Confirmed)
                          .SelectMany(x => x.Lines)
                          .GroupBy(x => x.PurchaseOrderLineNumber)
                          .Select(g => new
                          {
                              LineNumber = g.Key,
                              Quantity = g.Sum(l => l.QuantityReceived)
                          })
                          .ToDictionaryAsync(
                              x => x.LineNumber,
                              x => x.Quantity,
                              cancellationToken);

            foreach(var item in matchedLines)
            {
                var orderLine = item.OrderLine;
                var requestedQuantity = item.RequestLine.ReceivedQuantity;

                var previouslyReceived = receivedQuantities.GetValueOrDefault(orderLine.LineNumber, 0);

                var remainingQuantity = orderLine.Quantity - previouslyReceived;

                if (requestedQuantity > remainingQuantity)
                {
                    _logger.LogWarning(
                        "Over receiving attempted. PO: {PurchaseOrderId}, Product: {ProductId}, Requested: {Requested}, Remaining: {Remaining}",
                        request.PurchaseOrderId,
                        orderLine.ProductId,
                        requestedQuantity,
                        remainingQuantity);

                    return ApplicationErrors.OverReceiving;
                } //sdf
            }

            var receiptId = Guid.NewGuid();

            var receiptNumber =
                $"GR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";

            var receiptResult = ERP.Domain.Features.PurchaseReceipt.PurchaseReceipt.Create(
                receiptId,
                receiptNumber,
                purchaseOrder.Id,
                DateTimeOffset.UtcNow,
                request.Notes);

            if (receiptResult.IsError)
                return receiptResult.Errors;

            var receipt = receiptResult.Value;



            foreach (var item in matchedLines)
            {
                var orderLine = item.OrderLine;

                var lineResult = PurchaseReceiptLine.Create(
                    receiptId,
                    orderLine.LineNumber,
                    orderLine.ProductId,
                    item.RequestLine.ReceivedQuantity,
                    orderLine.UnitCost);

                if (lineResult.IsError)
                    return lineResult.Errors;

                var addLineResult = receipt.AddLine(lineResult.Value);

                if (addLineResult.IsError)
                    return addLineResult.Errors;
            }


            var response = new PurchaseReceiptResponses
            {
                PurchaseOrderId = purchaseOrder.Id,
                ReceiptDate = receiptResult.Value.ReceiptDate,

            };


            await _context.PurchaseReceipt.AddAsync(receipt, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);


            await _hybridCache.RemoveByTagAsync("purchasereceipt");


            _logger.LogInformation(
                "PurchaseReceipt_{ReceiptId} created for PurchaseOrder_{PurchaseOrderId}",
                receiptId,
                purchaseOrder.Id);

            return response;
        }

    }

    public sealed record MatchedLine(
    PurchaseOrderLine OrderLine,
    CreateReceiptLineCommand RequestLine);
}
