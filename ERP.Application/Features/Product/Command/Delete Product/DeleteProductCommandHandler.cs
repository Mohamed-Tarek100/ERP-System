using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.Delete_Product
{
    public class DeleteProductCommandHandler(IAppDbContext context,ILogger<DeleteProductCommandHandler>logger,HybridCache cache) : IRequestHandler<DeleteProductCommand, Result<Deleted>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<DeleteProductCommandHandler> _logger = logger;
        private readonly HybridCache _cache = cache;

        public async Task<Result<Deleted>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {

            var product = await _context.Product.Where(x => x.IsDeleted != true)
                .FirstOrDefaultAsync(x => x.Id == request.ProductId, cancellationToken);
            if(product is null)
            {
                _logger.LogWarning("Product not found");
                return ApplicationErrors.ProductNotFound;
            }

            product.Delete();

            await _context.SaveChangesAsync(cancellationToken);

            await _cache.RemoveByTagAsync("product", cancellationToken);

            _logger.LogInformation($"Product_{request.ProductId} is deleted successfully");

            return Result.Deleted;

        }
    }
}
