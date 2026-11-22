using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Product.Dto;
using ERP.Application.Features.Product.Mapper;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Query.Get_Product_ByID
{
    public class GetProductByIdQueryHandler(IAppDbContext context,ILogger<GetProductByIdQueryHandler>logger) : IRequestHandler<GetProductByIdQuery, Result<ProductDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetProductByIdQueryHandler> _logger = logger;

        public async Task<Result<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await context.Product
               .AsNoTracking()
               .Where(p => p.Id == request.id)          
               .Select(p => new ProductDto                
               {
                   Id = p.Id,
                   Name = p.Name,
                   Sku = p.Sku,
                   UnitPrice = p.UnitPrice,
                   CostPrice = p.CostPrice,
                   StockQuantity = p.StockQuantity,
                   ReorderLevel = p.ReorderLevel,
                   CategoryId = p.CategoryId
                   
               })
               .FirstOrDefaultAsync(cancellationToken);

            if (product is null)
            {
                _logger.LogError($"Product wiht id_{request.id} not found");   
                return ApplicationErrors.ProductNotFound;
            }

            return product;
            
            
        }
    }
}
