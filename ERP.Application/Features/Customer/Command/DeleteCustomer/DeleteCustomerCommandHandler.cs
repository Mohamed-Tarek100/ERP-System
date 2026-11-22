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

namespace ERP.Application.Features.Customer.Command.DeleteCustomer
{
    public class DeleteCustomerCommandHandler(
     IAppDbContext context, ILogger<DeleteCustomerCommandHandler>logger
 ) : IRequestHandler<DeleteCustomerCommand, Result<Deleted>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<DeleteCustomerCommandHandler> _logger = logger;

        public async Task<Result<Deleted>> Handle(
            DeleteCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var customer = await _context.Customer.Where(x=>x.IsDeleted==false)
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id,
                    cancellationToken);

            if (customer is null)
            {
                _logger.LogError($"Customer_{request.Id} not found ");
                return ApplicationErrors.CustomerNotFound;
            }

            customer.Delete();

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"Customer_{request.Id} deleted successfully");

            return Result.Deleted;
        }
    }
}
