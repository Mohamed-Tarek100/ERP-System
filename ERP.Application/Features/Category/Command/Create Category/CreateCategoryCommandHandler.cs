using ERP.Application.Common.Errors;
using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Category.Dto;
using ERP.Application.Features.Category.Mapper;
using ERP.Domain.Features.Category;
using ERP.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Category.Command.Create_Category
{
    public class CreateCategoryCommandHandler(IAppDbContext context,ILogger<CreateCategoryCommandHandler>logger,HybridCache cache) : IRequestHandler<CreateCategoryCommand, Result<CategoryDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<CreateCategoryCommandHandler> _logger = logger;
        private readonly HybridCache _cache = cache;

        public async Task<Result<CategoryDto>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var nameExist = await _context.Category.AnyAsync(x => x.Name == request.name,cancellationToken);

            if(nameExist)
            {
                _logger.LogError($"Name {request.name} is already exist");
                return ApplicationErrors.DuplicatedName;
            }

            var category = ERP.Domain.Features.Category.Category.Create(Guid.NewGuid(),request.name);

            if(category.IsError)
            {
                _logger.LogError("Category . create Failed");
                return category.Errors;
            }

            await _context.Category.AddAsync(category.Value);

            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("category");

            return category.Value.ToDto();

        }
    }
}
