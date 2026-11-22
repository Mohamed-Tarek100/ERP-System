using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Product.Command.Delete_Product
{
    public sealed record DeleteProductCommand(Guid ProductId) : IRequest<Result<Deleted>>;
    
}
