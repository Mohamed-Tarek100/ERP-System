using ERP.Application.Common.Interfaces;
using ERP.Application.Features.PurchaseOrder.Dto;
using ERP.Domain.Features.PurchaseOrder;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Query.GetPurchaseOrderByID
{
    public sealed record GetPurchaseOrderByIdQuery(Guid Id) : ICachedQuery<Result<PurchaseOrderDto>>
    {
        public string CacheKey => $"purchaseorder_{Id}";

        public string[] Tags => ["purchaseorder"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
