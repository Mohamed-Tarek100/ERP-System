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

namespace ERP.Application.Features.PeymentTerm.Command.DeactivePaymentTerm
{
    public class DeactivePaymentTermCommandHandler (IAppDbContext context,ILogger<DeactivePaymentTermCommandHandler>logger,HybridCache cache): IRequestHandler<DeactivePaymentTermCommand, Result<Updated>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<DeactivePaymentTermCommandHandler> _logger = logger;
        private readonly HybridCache _cache = cache;

        public async Task<Result<Updated>> Handle(DeactivePaymentTermCommand request, CancellationToken cancellationToken)
        {
            var term = await _context.PaymentTerm.FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, cancellationToken);

            if(term == null)
            {
                _logger.LogError("paymentTerm_{id} not found", request.Id);
                return ApplicationErrors.PaymentTermsNotFound;

            }

            term.Deactive();

            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("paymentterm");

            return Result.Updated;
        }
    }
}
