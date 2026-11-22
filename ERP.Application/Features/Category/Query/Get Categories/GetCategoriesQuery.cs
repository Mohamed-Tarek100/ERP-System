using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Category.Dto;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Category.Query.Get_Categories
{
    public sealed record GetCategoriesQuery(int page,int pageSize,string?serchTerm) : ICachedQuery<Result<PaginatedList<CategoryDto>>>
    {
        public string CacheKey => $"category:p={page}:ps={pageSize}" +
            $":q={(string.IsNullOrWhiteSpace(serchTerm) ? "-" : serchTerm)}";



        public string[] Tags => ["category"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);

    }
}
