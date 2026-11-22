using ERP.Application.Features.Users.Dtos;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.CreateUser
{
    public sealed record CreateUserCommand(string FirstName,string LastName,string Email,IList<string>Roles) : IRequest<Result>;
    
}
