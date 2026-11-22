using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Supplier.Dto;
using ERP.Application.Features.Supplier.Mapper;
using ERP.Domain.Features.Result;
using ERP.Domain.Features.Supplier;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Command.Create_Supplier
{
    public class CreateSupplierCommandHandler(
        IAppDbContext context,
        HybridCache cache,
        ILogger<CreateSupplierCommandHandler> logger,
        IPhoneValidator phoneValidator) : IRequestHandler<CreateSupplierCommand, Result<SupplierDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly HybridCache _cache = cache;
        private readonly ILogger<CreateSupplierCommandHandler> _logger = logger;
        private readonly IPhoneValidator _phoneValidator = phoneValidator;

        public async Task<Result<SupplierDto>> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
        {
            var companyname = request.CompanyName.Trim();
            var normalizedname = companyname.ToLower();

            var nameExist = await _context.Supplier.AnyAsync(x => x.ContactName == request.ContactName && x.CompanyName.ToLower() == normalizedname, cancellationToken);
            if(nameExist)
            {
                _logger.LogWarning("contact name or comapany name exist");
                return ApplicationErrors.DuplicatedName;

            }

            var paymenttermexist = await _context.PaymentTerm.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.PaymentTermId, cancellationToken);
            if(paymenttermexist is null)
            {
                _logger.LogWarning("PaymentTerm_{PaymentTermId} not found", request.PaymentTermId);
                return ApplicationErrors.PaymentTermsNotFound;
            }


            var e164Phone = _phoneValidator.ToE164(request.Phone);
            var supplier=ERP.Domain.Features.Supplier.Supplier.Create(Guid.NewGuid(), companyname, request.ContactName,request.Email,e164Phone!,request.PaymentTermId);

            if(supplier.IsError)
            {
                _logger.LogError("Create Supplier Go Wrong");
                return supplier.Errors;
            }

            await _context.Supplier.AddAsync(supplier.Value);

            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("supplier",cancellationToken);

           

            return new SupplierDto
            {
                Id = supplier.Value.Id,
                CompanyName=companyname,
                ContactName=supplier.Value.ContactName,
                Email=supplier.Value.Email,
                PaymentTermId=supplier.Value.PaymentTermId
                ,PaymentTermName=paymenttermexist.Name,
                Phone=e164Phone!
            };




            
        }
    }
}
