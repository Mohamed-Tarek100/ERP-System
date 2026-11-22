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

namespace ERP.Application.Features.Employee.Command.DeleteEmployee
{
    public class DeleteEmployeeCommandHandler (
        IAppDbContext context,
        HybridCache cache,ILogger<DeleteEmployeeCommandHandler>logger) : IRequestHandler<DeleteEmployeeCommand, Result<Deleted>>
    {
        private readonly IAppDbContext _context = context;
        private readonly HybridCache _cache = cache;
        private readonly ILogger<DeleteEmployeeCommandHandler> _logger = logger;

        public async Task<Result<Deleted>> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await  _context.Employee.FirstOrDefaultAsync(x => x.Id == request.id, cancellationToken);
            if(employee is null)
            {
                _logger.LogError($"Employee_{request.id} not found");
                return ApplicationErrors.EmployeeNotFound;
                
            }

            if(employee.IsDeleted==true)
            {
                _logger.LogWarning($"Employee_{request.id} is already deleted");
                return ApplicationErrors.AlreadyDeleted;
               
            }

            employee.Delete();

           await _context.SaveChangesAsync(cancellationToken);

            await _cache.RemoveByTagAsync("employee",cancellationToken);

            return Result.Deleted;   


        }
    }
}
