using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.PeymentTerm.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PeymentTerm.Query.Get_PaymentTerms
{
    public class GetPaymentTermsQueryHandler(IAppDbContext context,ILogger<GetPaymentTermsQueryHandler>logger) : IRequestHandler<GetPaymentTermQuery, Result<List<PaymentTermDtoDropdown>>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetPaymentTermsQueryHandler> _logger = logger;

        public async Task<Result<List<PaymentTermDtoDropdown>>> Handle(GetPaymentTermQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.PaymentTerm.AsNoTracking()
                .Where(x=>x.IsActive)
                .OrderBy(x=>x.DueDays)
                .Select(x => new PaymentTermDtoDropdown{Name= x.Name ,Id= x.Id}).ToListAsync(cancellationToken);

            if(result.Count == 0)
            {
                _logger.LogWarning("Payment Terms Not found");
                return ApplicationErrors.PaymentTermsNotFound;
                
            }

            return result ;

            
        }
    }
}
