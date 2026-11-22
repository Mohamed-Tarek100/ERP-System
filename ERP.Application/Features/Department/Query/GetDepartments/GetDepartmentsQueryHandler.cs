using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Department.Dto;
using ERP.Application.Features.Department.Mapper;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Department.Query.GetDepartments
{
    public class GetDepartmentsQueryHandler(IAppDbContext context,ILogger<GetDepartmentsQueryHandler>logger) : IRequestHandler<GetDepartmentsQuery, Result<PaginatedList<DepartmentDto>>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetDepartmentsQueryHandler> _logger = logger;

        public async Task<Result<PaginatedList<DepartmentDto>>> Handle(GetDepartmentsQuery request, CancellationToken cancellationToken)
        {
            var depratments =  _context.Department.AsNoTracking();

            if(depratments is null)
            {
                _logger.LogError("Depratments Not Found In Yuor data base");
                return ApplicationErrors.DepartmentsNotFound;
            }

            var count = await depratments.CountAsync(cancellationToken);

            var items = await depratments.Skip((request.page - 1) * (request.pageSize))
                .Take(request.pageSize)
                .Select(x=>new DepartmentDto
                {
                    DepartmentId=x.Id,
                    Name=x.Name
                })
                .ToListAsync(cancellationToken);

            return new PaginatedList<DepartmentDto>
            {
                Items = items,
                PageNumber = request.page,
                PageSize = request.pageSize,
                TotalCount = count,
                TotalPages = (int)Math.Ceiling(count / (double)request.pageSize)
            };



        }
    }
}
