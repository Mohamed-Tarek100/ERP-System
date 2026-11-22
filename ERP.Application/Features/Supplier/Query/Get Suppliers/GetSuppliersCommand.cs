using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Supplier.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Query.Get_Suppliers
{
    public sealed record GetSuppliersCommand(string ?searchTerm,int page,int pageSize) : ICachedQuery<Result<PaginatedList<SupplierDto>>>
    {
        public string CacheKey => $"supplier:p={page}:ps={pageSize}" +$":q={searchTerm ?? "-"}";

        public string[] Tags => ["supplier"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
