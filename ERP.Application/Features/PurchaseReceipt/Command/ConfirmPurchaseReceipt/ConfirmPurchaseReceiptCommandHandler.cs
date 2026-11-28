using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Product;
using ERP.Domain.Features.PurchaseReceipt;
using ERP.Domain.Features.PurchaseReceipt.Enums;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Features.PurchaseReceipt.Command.ConfirmPurchaseReceipt
{
    public class ConfirmPurchaseReceiptCommandHandler(IAppDbContext context)
        : IRequestHandler<ConfirmPurchaseReceiptCommand, Result>
    {
        private readonly IAppDbContext _context = context;

        public async Task<Result> Handle(
            ConfirmPurchaseReceiptCommand request,
            CancellationToken cancellationToken)
        {
            
            var purchaseReceipt = await _context.PurchaseReceipt
                .Include(x => x.Lines)
                .FirstOrDefaultAsync(
                    x => x.Id == request.ReceiptId,
                    cancellationToken);

            if (purchaseReceipt is null)
                return ApplicationErrors.PurchaseReceiptNotFound;

           
            if (purchaseReceipt.Status != PurchaseReceiptStatus.Draft)
                return ApplicationErrors.PurchaseReceiptAlreadyConfirmed;

            
            if (!purchaseReceipt.Lines.Any())
                return ApplicationErrors.PurchaseReceiptMustHaveLines;

            
            var purchaseOrder = await _context.PurchaseOrder.Include(x => x.Lines)
                .FirstOrDefaultAsync(x => x.Id == purchaseReceipt.PurchaseOrderId,cancellationToken);

            if (purchaseOrder is null)
                return ApplicationErrors.PurchaseOrderNotFound;
     

            var receivedQuantites = await _context.PurchaseReceipt
                .Where(x => x.Status == PurchaseReceiptStatus.Confirmed && x.PurchaseOrderId == purchaseOrder.Id)
                .SelectMany(x => x.Lines)
                .GroupBy(x => x.PurchaseOrderLineNumber)
                .Select(g => new
                {
                    LineNumber = g.Key,
                    Quantity = g.Sum(c => c.QuantityReceived)
                })
                .ToDictionaryAsync(
                x => x.LineNumber,
                x => x.Quantity,
                cancellationToken);



            
            foreach (var receiptLine in purchaseReceipt.Lines)
            {
                var orderLine = purchaseOrder.Lines.FirstOrDefault(x =>x.LineNumber == receiptLine.PurchaseOrderLineNumber);

                if (orderLine is null)
                    return ApplicationErrors.PurchaseOrderLineNotFound;

                var previouslyReceived = receivedQuantites.GetValueOrDefault(receiptLine.PurchaseOrderLineNumber,0);

                var remainingQuantity =
                    orderLine.Quantity - previouslyReceived;

                if (receiptLine.QuantityReceived > remainingQuantity)
                    return ApplicationErrors.OverReceiving;
            }

            
            var productIds = purchaseReceipt.Lines
                .Select(x => x.ProductId)
                .Distinct()
                .ToList();

            var products = await _context.Product
                .Where(x => productIds.Contains(x.Id))
                .ToDictionaryAsync(
                    x => x.Id,
                    cancellationToken);

            
            foreach (var receiptLine in purchaseReceipt.Lines)
            {
                if (!products.TryGetValue(receiptLine.ProductId,out var product))
                {
                    return ApplicationErrors.ProductNotFound;
                }

                var previousQuantity = product.StockQuantity;

                var stockResult = product.AdjustStock(receiptLine.QuantityReceived);

                if (stockResult.IsError)
                    return stockResult.Errors;

                var newQuantity = product.StockQuantity;

                var adjustmentResult =
                    StockAdjustment.ChangeStockQuantity(
                        product.Id,
                        receiptLine.QuantityReceived,
                        previousQuantity,
                        newQuantity,
                        $"Purchase Receipt: {purchaseReceipt.ReceiptNumber}"
                    );

                if (adjustmentResult.IsError)
                    return adjustmentResult.Errors;

                await _context.StockAdjustment.AddAsync(adjustmentResult.Value,cancellationToken);
            }

            
            var confirmResult = purchaseReceipt.Confirm();

            if (confirmResult.IsError)
                return confirmResult.Errors;


            foreach (var receiptLine in purchaseReceipt.Lines)
            {
                var lineNumber = receiptLine.PurchaseOrderLineNumber;

                var previouslyReceived = receivedQuantites.GetValueOrDefault(
                    lineNumber, 0);

                receivedQuantites[lineNumber] =
                    previouslyReceived + receiptLine.QuantityReceived;
            }

            var statusResult = purchaseOrder.UpdateReceivingStatus(receivedQuantites);

            if (statusResult.IsError)
                return statusResult.Errors;

         
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success;
        }
    }
}