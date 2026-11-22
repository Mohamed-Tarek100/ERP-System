using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Customer.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Query.GetCustomers
{
    public class GetCustomersQueryHandlerLire (IAppDbContext context): IRequestHandler<GetCustomersQuery, Result<PaginatedList<CustomerDto>>>
    {
        private readonly IAppDbContext _context = context;

        public async Task<Result<PaginatedList<CustomerDto>>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
        {
            var customers =  _context.Customer.Where(x => x.IsDeleted == false).AsNoTracking();
            var count =await customers.CountAsync(cancellationToken);

            var items = await customers.Skip((request.page - 1) * (request.pageSize))
                .Take(request.pageSize)
                .Select(x => new CustomerDto
                {
                    Id = x.Id,
                    TaxID = x.TaxId,
                    Address = x.Address,
                    City = x.City,
                    Country = x.Country,
                    Email = x.Email,
                    Name = x.Name,
                    Phone = x.Phone
                }).ToListAsync(cancellationToken);

            var result = new PaginatedList<CustomerDto>
            {
                Items = items,
                PageNumber = request.page,
                PageSize = request.pageSize,
                TotalCount = count,
                TotalPages = (int)Math.Ceiling(count / (double)request.pageSize)
            };

            return result;

        }
    }
}
