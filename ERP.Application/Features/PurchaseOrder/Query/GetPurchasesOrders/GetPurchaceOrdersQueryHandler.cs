using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.PurchaseOrder.Dto;
using ERP.Domain.Features.PurchaseOrder;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Query.GetPurchasesOrders
{
    public class GetPurchaceOrdersQueryHandler(IAppDbContext context) : IRequestHandler<GetPurchaseOrdersQuery, Result<PaginatedList<PurchaseOrderDto>>>
    {
        private readonly IAppDbContext _context = context;

        public async Task<Result<PaginatedList<PurchaseOrderDto>>> Handle(GetPurchaseOrdersQuery request, CancellationToken cancellationToken)
        {

            PurchaseOrderStatus? status = null;

            if (!string.IsNullOrWhiteSpace(request.StatusFilter))
            {
                if (!Enum.TryParse<PurchaseOrderStatus>(
                        request.StatusFilter, ignoreCase: true, out var parsed))
                {
                    return ApplicationErrors.InvalidStatus;
                }
                status = parsed;
            }


            var query = _context.PurchaseOrder.AsNoTracking()
                .Include(x => x.Supplier)
                .Include(x => x.Lines).ThenInclude(x => x.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.StatusFilter))
            {

                query = ApplyFilters(query, request.StatusFilter);
            }

            if(!string.IsNullOrWhiteSpace(request.searchTerm))
            {
                query=ApplySearch(query, request.searchTerm);
            }

            var count= await query.CountAsync(cancellationToken);

            var items = await query.Skip((request.page - 1) * (request.pageSize))
                .Take(request.pageSize).Select(x => new PurchaseOrderDto
                {
                    ExcpectedDelivery = x.ExpectedDelivery,
                    OrderDate= x.OrderDate,
                    PurchaseOrderId=x.Id,
                    SupplierId=x.SupplierId,
                    SupplierName=x.Supplier.ContactName,
                    Status=x.Status.ToString(),
                    TotalAmount=x.Total,
                    Items=x.Lines.Select(c=> new PurchaseOrderLineDto
                    {
                        LineNumber=c.LineNumber,
                        ProductId=c.ProductId,
                        ProductName=c.Product.Name,
                        Quantity=c.Quantity,
                        TotalForLine=c.LineTotal,
                        UnitCost=c.UnitCost,
                    }).ToList()
                }).ToListAsync(cancellationToken);


            return new PaginatedList<PurchaseOrderDto>
            {
                Items = items,
                PageNumber = request.page,
                PageSize = request.pageSize,
                TotalCount = count,
                TotalPages = (int)Math.Ceiling(count / (double)request.pageSize)
            };




        }


        private static IQueryable<ERP.Domain.Features.PurchaseOrder.PurchaseOrder>ApplyFilters
            (IQueryable<ERP.Domain.Features.PurchaseOrder.PurchaseOrder>entities,string status)
        {
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (Enum.TryParse<PurchaseOrderStatus>(
                        status, ignoreCase: true, out var statusss))
                {
                    entities = entities.Where(x => x.Status == statusss);
                }
                
            }
            return entities;
        }
        private static IQueryable<ERP.Domain.Features.PurchaseOrder.PurchaseOrder>ApplySearch
            (IQueryable<ERP.Domain.Features.PurchaseOrder.PurchaseOrder>entities,string searchTerm)
        {

            var normalized = searchTerm.Trim();

            return entities.Where(x => x.Supplier.CompanyName.Contains(normalized)
            || x.Supplier.ContactName.ToLower().Contains(normalized));

        }

    }
}
