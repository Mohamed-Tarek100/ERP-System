using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Query.GetUserById
{
    public sealed record GetUserByIdQuery(string Id) : IRequest<Result<UserDto>>;
    
}
