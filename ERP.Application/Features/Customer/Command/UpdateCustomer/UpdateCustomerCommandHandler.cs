using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Customer;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Command.UpdateCustomer
{
    public class UpdateCustomerCommandHandler(IAppDbContext context,ILogger<UpdateCustomerCommandHandler>logger) : IRequestHandler<UpdateCustomerCommand, Result<Updated>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<UpdateCustomerCommandHandler> _logger = logger;

        public async Task<Result<Updated>> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _context.Customer.Where(x => x.IsDeleted==false)
             .FirstOrDefaultAsync(
                 x => x.Id == request.Id,
                 cancellationToken);

            if (customer is null)
            {
                _logger.LogError($"customer_{request.Id} not found");
                return ApplicationErrors.CustomerNotFound;
            }


            if (request.Email is not null)
            {
                var emailExists = await _context.Customer
                    .AnyAsync(
                        x => x.Email == request.Email && x.Id != request.Id,
                        cancellationToken);

                if (emailExists)
                {
                    _logger.LogError($"email_{request.Email} is already exist");
                    return ApplicationErrors.DuplicatedEmail;
                }
            }

            
            if (request.TaxId is not null)
            {
                var taxIdExists = await _context.Customer
                    .AnyAsync(
                        x => x.TaxId == request.TaxId && x.Id != request.Id,
                        cancellationToken);

                if (taxIdExists)
                {
                    _logger.LogError($"Tax Id_{request.TaxId} is already exist");
                    return ApplicationErrors.TaxIdExist;
                }
            }
            var result = customer.Update(
                request.Name,
                request.Email,
                request.Phone,
                request.Address,
                request.City,
                request.Country,
                request.TaxId);

            if (result.IsError)
                return result.Errors;

            await context.SaveChangesAsync(cancellationToken);

            return Result.Updated;
        }
    }
}
