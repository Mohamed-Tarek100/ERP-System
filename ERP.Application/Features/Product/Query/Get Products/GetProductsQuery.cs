using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Product.Dto;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Query.Get_Products
{
    public sealed record GetProductsQuery(int page,int pageSize,string? searchTerm, Guid? CategoryId,bool ?LowStock) : ICachedQuery<Result<PaginatedList<ProductDto>>>
    {
        public string CacheKey =>
    $"product:p={page}:ps={pageSize}:q={searchTerm ?? "-"}:c={CategoryId?.ToString() ?? "-"}:ls={LowStock?.ToString().ToLower() ?? "-"}";




        public string[] Tags => ["product"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
