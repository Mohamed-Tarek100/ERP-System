using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Customer.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Query.GetCustomerById
{
    public sealed record GetCustomerByIdQuery(Guid id) : ICachedQuery<Result<CustomerDto>>
    {
        public string CacheKey =>"customer";

        public string[] Tags => ["customer"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
