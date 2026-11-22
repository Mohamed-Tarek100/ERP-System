using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Command.Update_PurchaseOrder_Status
{
    public class UpdatePurchaseOrderStatusCommandHandler(IAppDbContext context,HybridCache cache) : IRequestHandler<UpdatePurchaseOrderStatusCommand, Result<Updated>>
    {
        private readonly IAppDbContext _context = context;
        private readonly HybridCache _cache = cache;

        public async Task<Result<Updated>> Handle(UpdatePurchaseOrderStatusCommand request, CancellationToken cancellationToken)
        {
            var purchase=await _context.PurchaseOrder.FirstOrDefaultAsync(x=>x.Id== request.Id);
            if(purchase is null)
            {
                return ApplicationErrors.PurchaseOrderNotFound;
            }

            if(!Enum.TryParse<Domain.Features.PurchaseOrder.PurchaseOrderStatus>(request.Status,ignoreCase:true, out var newstatus))
            {
                return ApplicationErrors.InvalidStatus;
            }

            var check = purchase.TryChangeStatus(newstatus);
            if(!check)
            {
                return ApplicationErrors.InvalidStatus;
            }

             

            await _context.SaveChangesAsync(cancellationToken);

            await _cache.RemoveByTagAsync("purchaseorder");

            return Result.Updated;


        }
    }
}
