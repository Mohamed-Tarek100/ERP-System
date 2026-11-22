using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Supplier.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Query.Get_Supplier_ById
{
    public class GetSupplierByIdQueryHandler(IAppDbContext context,ILogger<GetSupplierByIdQueryHandler>logger) : IRequestHandler<GetSupplierByIdQuery, Result<SupplierDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetSupplierByIdQueryHandler> _logger = logger;

        public async Task<Result<SupplierDto>> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _context.Supplier.AsNoTracking().Include(x=>x.PaymentTerm).FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == request.Id, cancellationToken);

            if(supplier is null)
            {
                _logger.LogWarning("supplier{Id}not found", request.Id);
                return ApplicationErrors.SupplierNotFound;
            }

            return new SupplierDto
            {
                Id = request.Id,
                Email = supplier.Email,
                CompanyName = supplier.CompanyName,
                ContactName = supplier.ContactName,
                PaymentTermId = supplier.PaymentTermId,
                Phone = supplier.Phone,
                PaymentTermName = supplier.PaymentTerm.Name
            };



        }
    }
}
