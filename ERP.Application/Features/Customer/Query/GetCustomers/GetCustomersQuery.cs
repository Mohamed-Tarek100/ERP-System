using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Customer.Dto;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Query.GetCustomers
{
    public sealed record GetCustomersQuery(int page,int pageSize) : ICachedQuery<Result<PaginatedList<CustomerDto>>>
    {
        public string CacheKey => "customer";

        public string[] Tags => ["customer"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
