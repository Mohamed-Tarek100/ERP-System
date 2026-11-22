using ERP.Application.Features.Product.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.CreateProduct
{
    public sealed record CreateProductcommand(string Name,string Sku,Guid CategoryId,decimal unitPrice,decimal CostPrice,int stockQuantity,int reorderLevel) :
        IRequest<Result<ProductDto>>;
    
  
}
