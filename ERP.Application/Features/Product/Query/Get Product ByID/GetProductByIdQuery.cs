using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Product.Dto;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Query.Get_Product_ByID
{
    public sealed record GetProductByIdQuery (Guid id): ICachedQuery<Result<ProductDto>>
    {
        public string CacheKey => $"product_{id}";

        public string[] Tags =>["product"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
