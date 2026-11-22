using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Employee.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Query.GetEmployees
{
    public class GetEmployeesQueryHandler(IAppDbContext context,ILogger<GetEmployeesQueryHandler>logger) : IRequestHandler<GetEmployeesQuery,Result< PaginatedList<EmployeeDto>>>

    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetEmployeesQueryHandler> _logger = logger;

        public async Task<Result<PaginatedList<EmployeeDto>>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
        {
            var employees =  _context.Employee.Where(x=>x.IsDeleted==false).AsNoTracking().AsQueryable();

            var count = await employees.CountAsync(cancellationToken);
            var items = await employees.Skip((request.Page - 1) * (request.PageSize))
                .Take(request.PageSize)
                .Select(x => new EmployeeDto
                {
                    EmployeeId = x.Id,
                    DepartmentId = x.DepartmentId,
                    hireDate = x.hireDate,
                    Email = x.Email,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Phone = x.Phone,
                    Position = x.Position,
                    Salary = x.Salary
                }).ToListAsync(cancellationToken);

            if(items is null)
            {
                return ApplicationErrors.EmployeeNotFound;
            }

            return new PaginatedList<EmployeeDto>
            {
                Items = items,
                PageNumber = request.Page,
                PageSize = request.PageSize,
                TotalCount = count,
                TotalPages = (int)Math.Ceiling(count / (double)request.PageSize)
            };
        }
    }
}
