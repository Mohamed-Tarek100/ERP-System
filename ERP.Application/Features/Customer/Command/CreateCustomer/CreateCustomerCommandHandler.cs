using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Customer.Dto;
using ERP.Application.Features.Customer.Mapper;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Command.CreateCustomer
{
    public class CreateCustomerCommandHandler(IAppDbContext context,ILogger<CreateCustomerCommandHandler>logger,HybridCache cache) : IRequestHandler<CreateCustomerCommand, Result<CustomerDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<CreateCustomerCommandHandler> _logger = logger;
        private readonly HybridCache _cache = cache;

        public async  Task<Result<CustomerDto>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {

            var isEmailExist = await _context.Customer.AsNoTracking()
                .AnyAsync(x => x.Email.ToLower() == request.email.ToLower(), cancellationToken);
            if(isEmailExist )
            {
                _logger.LogError("email is already exist");
                return ApplicationErrors.DuplicatedEmail;
            }

            var isTaxIdexist= await _context.Customer.AsNoTracking()
                .AnyAsync(x => x.TaxId.ToLower() == request.taxid.ToLower(), cancellationToken);

            if(isTaxIdexist)
            {
                _logger.LogError("Tax id is already exist");
                return ApplicationErrors.TaxIdExist;
            }

            var customerResult = ERP.Domain.Features.Customer.Customer.Create(
                Guid.NewGuid(),
                request.name,
                request.email,
                request.phone,
                request.address,
                request.city,
                request.country,
                request.taxid);

            if (customerResult.IsError)
                return customerResult.Errors.First();

            _context.Customer.Add(customerResult.Value);

            await _context.SaveChangesAsync(cancellationToken);

            await _cache.RemoveByTagAsync("customer");


            return customerResult.Value.ToDto();
        }
    }
}
