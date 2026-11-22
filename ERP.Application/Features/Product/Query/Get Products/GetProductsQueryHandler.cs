using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Product.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Query.Get_Products
{
    public class GetProductsQueryHandler(IAppDbContext context) : IRequestHandler<GetProductsQuery, Result<PaginatedList<ProductDto>>>
    {
        private readonly IAppDbContext _context = context;

        public async  Task<Result<PaginatedList<ProductDto>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {

            var products = _context.Product.AsNoTracking().AsQueryable();

            products = ApplyFilters(products, request);
            
            if(!string.IsNullOrWhiteSpace(request.searchTerm))
            {
                products = ApplySearchTerm(products, request.searchTerm);
            }

            var count = await products.CountAsync(cancellationToken);

            var result = await products.OrderBy(x => x.Name)
                .Skip((request.page - 1) * (request.pageSize))
                .Take(request.pageSize)
                .Select(x => new ProductDto
                {
                    Id = x.Id,
                    CategoryId = x.CategoryId,
                    Name = x.Name,
                    CostPrice = x.CostPrice,
                    StockQuantity = x.StockQuantity,
                    Sku = x.Sku,
                    ReorderLevel = x.ReorderLevel,
                    UnitPrice = x.UnitPrice
                }).ToListAsync(cancellationToken);


            return new PaginatedList<ProductDto>
            {
                Items = result,
                PageNumber=request.page,
                PageSize=request.pageSize,
                TotalCount = count,
                TotalPages = (int)Math.Ceiling(count / (double)request.pageSize)

            };
            

           

        }


        private static IQueryable<Domain.Features.Product.Product>
    ApplySearchTerm(IQueryable<Domain.Features.Product.Product> products, string searchTerm)
        {
            var pattern = $"%{searchTerm.Trim()}%";

            return products.Where(x =>
                EF.Functions.Like(x.Name, pattern) ||
                EF.Functions.Like(x.Sku, pattern));

        }

        private static IQueryable<Domain.Features.Product.Product> ApplyFilters(
        IQueryable<Domain.Features.Product.Product> products,
        GetProductsQuery request)
        {
            

            if(request.CategoryId.HasValue&& request.CategoryId != Guid.Empty)
            {
                products=products.Where(x=>x.CategoryId== request.CategoryId.Value);
            }

            if(request.LowStock.HasValue&&request.LowStock.Value==false)
            {
                products = products.Where(x => x.StockQuantity> x.ReorderLevel);
            }

            if(request.LowStock.HasValue&&request.LowStock.Value==true)
            {
                products = products.Where(x => x.StockQuantity <= x.ReorderLevel);
            }
            return products;
        }

    }
}
