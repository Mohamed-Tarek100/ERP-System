using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Product.Dto;
using ERP.Application.Features.Product.Mapper;
using ERP.Domain.Features.Product;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.CreateProduct
{
    public class CreateProductCommandHandler(IAppDbContext context, ILogger<CreateProductCommandHandler> logger,HybridCache cache): IRequestHandler<CreateProductcommand, Result<ProductDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<CreateProductCommandHandler> _logger = logger;
        private readonly HybridCache _cache = cache;

        public async Task<Result<ProductDto>> Handle(CreateProductcommand request, CancellationToken cancellationToken)
        {
            var productExist = await _context.Product.Where(x => x.Sku == request.Sku || x.Name == request.Name)
                .Select(x => new { x.Name, x.Sku })
                .FirstOrDefaultAsync(cancellationToken);

            if(productExist!= null)
            {
                if(productExist.Sku == request.Sku)
                {
                    _logger.LogError("Sku Is already Exist");
                    return ApplicationErrors.SkuDuplicated;
                }
                if(productExist.Name == request.Name)
                {
                    _logger.LogError("Name Is alredy exist");
                    return ApplicationErrors.DuplicatedName;
                }
            }

            var exsiting = await _context.Category.AnyAsync(x => x.Id == request.CategoryId);

            if(!exsiting)
            {
                _logger.LogError("category is not exist");
                return ApplicationErrors.CategoryIDNotFound;
            }

            var product = ERP.Domain.Features.Product.Product.Create(Guid.NewGuid(), request.Name, request.Sku, request.CategoryId, request.unitPrice, request.CostPrice, request.stockQuantity, request.reorderLevel);

            if(product.IsError)
            {
                _logger.LogError("Create Product Go Wrong");
                return product.Errors;
            }

            await _context.Product.AddAsync(product.Value);

            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("product");

            return product.Value.ToDto();



            
            
        }
    }
}
