using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Product;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.Update_Product
{
    public class UpdateProductCommandHandler(IAppDbContext context,HybridCache cache) : IRequestHandler<UpdateProductCommand, Result<Updated>>
    {
        private readonly IAppDbContext _context = context;
        private readonly HybridCache _cache = cache;

        public async Task<Result<Updated>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _context.Product
           .FirstOrDefaultAsync(
               p => p.Id == request.Id,
               cancellationToken);

            if (product is null)
                return ApplicationErrors.ProductNotFound;

            var skuExists = await _context.Product
                .AnyAsync(
                    p => p.Sku == request.Sku && p.Id != request.Id,
                    cancellationToken);

            if (skuExists)
                return ApplicationErrors.SkuDuplicated;

            if (request.CategoryId.HasValue)
            {
                var categoryExists = await _context.Category
                    .AnyAsync(
                        c => c.Id == request.CategoryId.Value,
                        cancellationToken);

                if (!categoryExists)
                    return ProductError.InvalidInput;
            }

            var result = product.Update(
                request.Name,
                request.Sku,
                request.CategoryId,
                request.UnitPrice,
                request.CostPrice,
                request.ReorderLevel);

            if (result.IsError)
                return result.Errors;

            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("product");

            return result;
        }
    }
}
