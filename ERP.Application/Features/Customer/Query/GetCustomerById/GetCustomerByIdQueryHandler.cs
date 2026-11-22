using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Customer.Dto;
using ERP.Application.Features.Customer.Mapper;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Query.GetCustomerById
{
    public class GetCustomerByIdQueryHandler(IAppDbContext context,ILogger<GetCustomerByIdQueryHandler>logger) : IRequestHandler<GetCustomerByIdQuery, Result<CustomerDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetCustomerByIdQueryHandler> _logger = logger;

        public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            var customer = await _context.Customer.Where(x=>x.IsDeleted==false).AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.id, cancellationToken);

            if(customer is null)
            {
                _logger.LogError("Customer not found!!!!!");
                return ApplicationErrors.CustomerNotFound;
            }

            return customer.ToDto();



        }
    }
}
