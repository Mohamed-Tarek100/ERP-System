using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.PeymentTerm.Dto;
using ERP.Application.Features.PeymentTerm.Mapper;
using ERP.Domain.Features.Payment_Terms;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PeymentTerm.Command.CreatePaymentTerm
{
    public class CreatePaymentTermCommandHandler(
        IAppDbContext context,
        ILogger<CreatePaymentTermCommandHandler> logger,
        HybridCache cache) : IRequestHandler<CreatePaymentTermCommand, Result<PaymentTermDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<CreatePaymentTermCommandHandler> _logger = logger;
        private readonly HybridCache _cache = cache;

        public async Task<Result<PaymentTermDto>> Handle(CreatePaymentTermCommand request, CancellationToken cancellationToken)
        {
            var name = request.Name.Trim();

            var nameExist=await _context.PaymentTerm.AnyAsync(x => x.Name == name);

            if(nameExist)
            {
                _logger.LogWarning("Name_{} is already exist", name);
                return ApplicationErrors.DuplicatedName;
            }

            var result = PaymentTerm.Create(Guid.NewGuid(), name, request.DueDays, request.DiscountDays, request.DiscountPercent);

            if(result.IsError)
            {
                _logger.LogError("Create Payment Term Go Wrong");
                return result.Errors;
            }

            await _context.PaymentTerm.AddAsync(result.Value,cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await _cache.RemoveByTagAsync("paymentterm",cancellationToken);

           return result.Value.ToDto();
        }
    }
}
