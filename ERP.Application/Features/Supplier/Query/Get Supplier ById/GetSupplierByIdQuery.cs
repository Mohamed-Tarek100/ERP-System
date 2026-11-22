using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Supplier.Dto;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Query.Get_Supplier_ById
{
    public sealed record GetSupplierByIdQuery(Guid Id) : ICachedQuery<Result<SupplierDto>>
    {
        public string CacheKey => $"supplier{Id}";

        public string[] Tags => ["supplier"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
