using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.PurchaseOrder.Dto;
using ERP.Application.Features.PurchaseOrder.Mapper;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Query.GetPurchaseOrderByID
{
    public class GetPurchaseOrderByIdQueryHandler(IAppDbContext context,ILogger<GetPurchaseOrderByIdQueryHandler>logger) : IRequestHandler<GetPurchaseOrderByIdQuery, Result<PurchaseOrderDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetPurchaseOrderByIdQueryHandler> _logger = logger;

        public async Task<Result<PurchaseOrderDto>> Handle(GetPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
    "GetPurchaseOrderById Handler Executed for {Id}",
    request.Id);
            var purchase=await _context.PurchaseOrder.AsNoTracking().Include(x=>x.Supplier).Include(x=>x.Lines).ThenInclude(x=>x.Product).FirstOrDefaultAsync(x=>x.Id==request.Id,cancellationToken);

            if(purchase is null)
            {
                _logger.LogWarning("purchase order{id} not found", request.Id);
                return ApplicationErrors.PurchaseOrderNotFound;
            }

            return purchase.ToDto()
;

        }
    }
}
