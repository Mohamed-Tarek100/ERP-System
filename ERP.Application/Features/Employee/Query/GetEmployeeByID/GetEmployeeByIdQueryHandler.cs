using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Employee.Dto;
using ERP.Application.Features.Employee.Mapper;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Query.GetEmployeeByID
{
    public class GetEmployeeByIdQueryHandler(IAppDbContext context,ILogger<GetEmployeeByIdQueryHandler>logger) : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetEmployeeByIdQueryHandler> _logger = logger;

        public async Task<Result<EmployeeDto>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var Employee = await _context.Employee.Where(x=>x.IsDeleted==false).AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);


            if(Employee is null)
            {
                _logger.LogError("Employee not found");
                return ApplicationErrors.EmployeeNotFound;
            }



            return Employee.ToDto();



        }
    }
}
