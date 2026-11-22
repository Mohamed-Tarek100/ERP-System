using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Features.Employee;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Command.UpdateEmployee
{
    public class UpdateEmployeeCommandHandler(IAppDbContext context,ILogger<UpdateEmployeeCommandHandler>logger,HybridCache cache) : IRequestHandler<UpdateEmployeeCommand, Result<Updated>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<UpdateEmployeeCommandHandler> _logger = logger;
        private readonly HybridCache _cache = cache;

        public async Task<Result<Updated>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _context.Employee
            .FirstOrDefaultAsync(
                x => x.Id == request.id,
                cancellationToken);

            if (employee is null)
            {
                _logger.LogWarning(
                    "Employee {EmployeeId} not found",
                    request.id);

                return ApplicationErrors.EmployeeNotFound;
            }

            
            if (request.Email is not null)
            {
                var emailExists = await _context.Employee
                    .AnyAsync(
                        x => x.Email == request.Email &&
                             x.Id != request.id,
                        cancellationToken);

                if (emailExists)
                    return ApplicationErrors.DuplicatedEmail;
            }

            
            var result = employee.Update(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Phone,
                request.Position,
                request.Salary,
                request.HireDate,
                request.DepartmentId);

            if (result.IsError)
                return result.Errors;

            
            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("employee",cancellationToken); 

            return Result.Updated;
        }
    }
}
