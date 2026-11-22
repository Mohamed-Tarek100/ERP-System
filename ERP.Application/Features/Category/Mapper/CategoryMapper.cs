using ERP.Application.Features.Category.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Category.Mapper
{
    public static class CategoryMapper
    {


        public static CategoryDto ToDto(this ERP.Domain.Features.Category.Category entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            return new CategoryDto
            {
                Id = entity.Id,
                Name = entity.Name
            };
        }
        public static List<CategoryDto> ToDto(this IEnumerable< ERP.Domain.Features.Category.Category> entities)
        {
            return [.. entities.Select(x => x.ToDto())];
        }


    }
}
