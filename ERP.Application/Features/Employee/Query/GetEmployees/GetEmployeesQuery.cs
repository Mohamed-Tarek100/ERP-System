using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Employee.Dto;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Query.GetEmployees
{
    public sealed record GetEmployeesQuery(int Page,int PageSize) : ICachedQuery<Result<PaginatedList<EmployeeDto>>>
    {
        public string CacheKey => "employee";

        public string[] Tags => ["employee"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
