using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Employee.Dto;
using ERP.Application.Features.Employee.Mapper;
using ERP.Domain.Features.Employee;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Command.CreateEmployee
{
    public class CreateEmployeeCommandHandler(IAppDbContext context,HybridCache cache,ILogger<CreateEmployeeCommandHandler>logger) : IRequestHandler<CreateEmployeeCommand, Result<EmployeeDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly HybridCache _cache = cache;
        private readonly ILogger<CreateEmployeeCommandHandler> _logger = logger;

        public async Task<Result<EmployeeDto>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {

            var isEmailexist=await _context.Employee.AsNoTracking().AnyAsync(x=>x.Email==request.Email,cancellationToken);
            if(isEmailexist)
            {
                _logger.LogError($"there is employee use this email {request.Email}");
                return ApplicationErrors.DuplicatedEmail;
            }

            var isDeptexist = await _context.Department.AsNoTracking().AnyAsync(x => x.Id == request.DepartmentId,cancellationToken);

            if(!isDeptexist)
            {
                _logger.LogError("the department is not found");
                return ApplicationErrors.DepartmentsNotFound;
            }


            var employee = ERP.Domain.Features.Employee.Employee.Create(Guid.NewGuid(),
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone,
            request.Position,
            request.Salary,
            request.HireDate,
            request.DepartmentId);

            if(!employee.IsSuccess)
            {
                _logger.LogError("Create Employee Go Wrong");
                var error = employee.Errors.FirstOrDefault();
                return Error.Failure(error.Code, error.Description);
            }

           await  _context.Employee.AddAsync(employee.Value);

            await _context.SaveChangesAsync(cancellationToken);

            await _cache.RemoveByTagAsync("employee",cancellationToken);

            var result = employee.Value;

            _logger.LogInformation($"Employee Created Successfully wiht id {employee.Value.Id}");

            return result.ToDto();



            





            throw new NotImplementedException();
        }
    }
}
