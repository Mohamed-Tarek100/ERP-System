using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Employee.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Query.GetEmployeeByID
{
    public sealed record GetEmployeeByIdQuery(Guid Id) : ICachedQuery<Result<EmployeeDto>>
    {
        public string CacheKey => "employee";

        public string[] Tags => ["employee"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
