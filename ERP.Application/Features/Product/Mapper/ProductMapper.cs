using ERP.Application.Features.Product.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Mapper
{
    public static class ProductMapper
    {

        public static ProductDto ToDto(this ERP.Domain.Features.Product.Product entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            return new ProductDto
            {
                CategoryId = entity.CategoryId,
                Id= entity.Id,
                Sku= entity.Sku,
                CostPrice= entity.CostPrice,
                Name= entity.Name,
                StockQuantity= entity.StockQuantity,
                ReorderLevel=entity.ReorderLevel,
                UnitPrice= entity.UnitPrice

            };
        }


        public static List<ProductDto> ToDtos(this IEnumerable<ERP.Domain.Features.Product.Product>entities)
        {
            return [.. entities.Select(x => x.ToDto())];
        }

    }
}
