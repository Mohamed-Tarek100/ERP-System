using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Product;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.Adjust_Stock
{
    public class AdjustStockCommandHandler(IAppDbContext context,ILogger<AdjustStockCommandHandler>longger) : IRequestHandler<AdjustStockCommand, Result<Updated>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<AdjustStockCommandHandler> _longger = longger;

        public async Task<Result<Updated>> Handle(AdjustStockCommand request, CancellationToken cancellationToken)
        {

            var product = await  _context.Product.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if(product is null)
            {
                _longger.LogWarning($"Product{request.Id} not found");
                return ApplicationErrors.ProductNotFound;
            }

           

            
            var previousQuantity = product.StockQuantity;
            var newQuantity = previousQuantity + request.QuantityCahnge;

            if (newQuantity < 0)
            {
                return StockAdjustmentError.InsufficientStock;
            }

            
            var adjustmentResult = StockAdjustment.ChangeStockQuantity(
                product.Id,
                request.QuantityCahnge,
                previousQuantity,
                newQuantity,
                request.reoson!);

            if (adjustmentResult.IsError)
            {
                return adjustmentResult.Errors;
            }

           
            product.AdjustStock(request.QuantityCahnge);

            
            context.StockAdjustment.Add(adjustmentResult.Value);

            
            await context.SaveChangesAsync(cancellationToken);

            return Result.Updated;


        }
    }
}
