using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Department.Dto;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Department.Query.GetDepartments
{
    public sealed record GetDepartmentsQuery(int page, int pageSize) : ICachedQuery<Result<PaginatedList<DepartmentDto>>>
    {
        public string CacheKey => "department";

        public string[] Tags => ["department"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
