using ERP.Application.Features.Category.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Category.Command.Create_Category
{
    public sealed record CreateCategoryCommand(string name) : IRequest<Result<CategoryDto>>;
    
}
