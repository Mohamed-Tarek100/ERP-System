using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.Category.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Category.Query.Get_Categories
{
    public class GetCategoriesQueryHandler(IAppDbContext context) : IRequestHandler<GetCategoriesQuery, Result<PaginatedList<CategoryDto>>>
    {
        private readonly IAppDbContext _context = context;

        public async Task<Result<PaginatedList<CategoryDto>>> Handle(
    GetCategoriesQuery request,
    CancellationToken cancellationToken)
        {
            var categories = _context.Category
                .AsNoTracking()
                .AsQueryable();

            categories = ApplySearchTerm(categories, request.serchTerm);

            var count = await categories.CountAsync(cancellationToken);

            var items = await categories
                .OrderBy(x => x.Name)
                .Skip((request.page - 1) * request.pageSize)
                .Take(request.pageSize)
                .Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);

            return new PaginatedList<CategoryDto>
            {
                Items = items,
                PageNumber = request.page,
                PageSize = request.pageSize,
                TotalCount = count,
                TotalPages = (int)Math.Ceiling(
                    count / (double)request.pageSize)
            };
        }

        private static IQueryable<ERP.Domain.Features.Category.Category> ApplySearchTerm(
            IQueryable<ERP.Domain.Features.Category.Category> entities,
            string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return entities;

            var normalized = searchTerm.Trim();

            return entities.Where(c =>
                EF.Functions.Like(c.Name, $"%{normalized}%"));
        }
    }
}
