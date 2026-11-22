using ERP.Application.Common.Models;
using ERP.Application.Features.Identity.Dtos;
using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Result;
using MediatR;
using MediatR.Pipeline;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Query.GetUsers
{
    public record GetUsersQuery(int page,
    int PageSize) : IRequest<Result<PaginatedList<UserDto>>>;
   
}
