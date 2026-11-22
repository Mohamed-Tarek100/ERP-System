using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.PurchaseOrder.Dto;
using ERP.Domain.Features.PurchaseOrder;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Query.GetPurchasesOrders
{
    public sealed record GetPurchaseOrdersQuery (int page,int pageSize,string? searchTerm,string ?StatusFilter): ICachedQuery<Result<PaginatedList<PurchaseOrderDto>>>
    {
        public string CacheKey => $"purchaseorder:p={page}:ps={pageSize}" + $":q={searchTerm ?? "-"}" + $":sf={StatusFilter ?? "-"}";

        public string[] Tags => ["purchaseorder"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
