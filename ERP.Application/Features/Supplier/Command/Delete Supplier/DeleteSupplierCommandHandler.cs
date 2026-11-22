using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Command.Delete_Supplier
{
    public class DeleteSupplierCommandHandler(IAppDbContext context,ILogger<DeleteSupplierCommandHandler>logger,HybridCache cache) : IRequestHandler<DeleteSupplierCommand, Result<Deleted>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<DeleteSupplierCommandHandler> _logger = logger;
        private readonly HybridCache _cache = cache;

        public async Task<Result<Deleted>> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
        {

            var supplier = await _context.Supplier.Where(x => !x.IsDeleted).FirstOrDefaultAsync(x => x.Id == request.id, cancellationToken);

            if(supplier is null)
            {
                _logger.LogWarning("supplier{id} not found", request.id);
                return ApplicationErrors.SupplierNotFound;
            }

            supplier.Delete();

            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("supplier", cancellationToken);


            return Result.Deleted;
        }
    }
}
