using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Supplier.Dto;
using ERP.Domain.Features.Product;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Query.Get_Suppliers
{
    public class GetSuppliersCommandHandler(IAppDbContext context,ILogger<GetSuppliersCommandHandler>logger) : IRequestHandler<GetSuppliersCommand, Result<PaginatedList<SupplierDto>>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetSuppliersCommandHandler> _logger = logger;

        public async Task<Result<PaginatedList<SupplierDto>>> Handle(GetSuppliersCommand request, CancellationToken cancellationToken)
        {
            var query =  _context.Supplier.AsNoTracking().Where(x => !x.IsDeleted).Include(x => x.PaymentTerm).AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.searchTerm))
            {
                query = ApplySearchTerm(query, request.searchTerm);
            }
            var count =await  query.CountAsync(cancellationToken);

            var items = await query.Skip((request.page - 1) * (request.pageSize))
                .Take(request.pageSize)
                .Select(x => new SupplierDto
                {
                    Id = x.Id,
                    CompanyName = x.CompanyName,
                    ContactName = x.ContactName,
                    Email = x.Email,
                    Phone = x.Phone,
                    PaymentTermId = x.PaymentTermId,
                    PaymentTermName = x.PaymentTerm.Name
                }).ToListAsync(cancellationToken);

            return new PaginatedList<SupplierDto>
            {
                Items = items,
                PageSize = request.pageSize,
                PageNumber=request.page,
                TotalCount = count,
                TotalPages= (int)Math.Ceiling(count / (double)request.pageSize)
            };




        }

        private static IQueryable<ERP.Domain.Features.Supplier.Supplier>
    ApplySearchTerm(IQueryable<ERP.Domain.Features.Supplier.Supplier> suppliers, string searchTerm)
        {
            var pattern = $"%{searchTerm.Trim()}%";

            return suppliers.Where(x =>
                EF.Functions.Like(x.CompanyName, pattern) ||
                EF.Functions.Like(x.ContactName, pattern));
        }
    }
}
