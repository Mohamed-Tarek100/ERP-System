using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Supplier.Dto;
using ERP.Domain.Features.Result;
using ERP.Domain.Features.Supplier;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Command.Update_Supplier
{
    public class UpdateSupplierCommandHandler(IAppDbContext context,HybridCache cache,
    ILogger<UpdateSupplierCommandHandler> logger) : IRequestHandler<UpdateSupplierCommand, Result<Updated>>
    {
        private readonly IAppDbContext _context = context;
        private readonly HybridCache _cache = cache;
        private readonly ILogger<UpdateSupplierCommandHandler> _logger = logger;

        public async Task<Result<Updated>> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = await _context.Supplier
           .FirstOrDefaultAsync(
               x => x.Id == request.Id,
               cancellationToken);

            if (supplier is null)
                return ApplicationErrors.SupplierNotFound;

            if (supplier.IsDeleted)
                return ApplicationErrors.SupplierNotFound;

            
            if (request.CompanyName is not null)
            {
                var companyName = request.CompanyName.Trim();

                var duplicateExists = await _context.Supplier
                    .AnyAsync(
                        x => x.Id != request.Id &&
                             x.CompanyName.ToUpper() == companyName.ToUpper(),
                        cancellationToken);

                if (duplicateExists)
                    return ApplicationErrors.DuplicatedCompanyName;
            }

            
            if (request.PaymentTermId.HasValue)
            {
                var paymentTermExists = await _context.PaymentTerm
                    .AnyAsync(
                        x => x.Id == request.PaymentTermId.Value &&
                             x.IsActive,
                        cancellationToken);

                if (!paymentTermExists)
                    return ApplicationErrors.PaymentTermsNotFound;
            }

            
            var updateResult = supplier.Update(
                request.CompanyName,
                request.ContactName,
                request.Email,
                request.Phone,
                request.PaymentTermId);

            if (updateResult.IsError)
                return updateResult.Errors;

            // 5. Save changes
            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("supplier");
           

            _logger.LogInformation(
                "Supplier {SupplierId} updated successfully",
                supplier.Id);

            return Result.Updated;
           

        }
    }
}
