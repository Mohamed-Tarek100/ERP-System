using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.UpdateUser
{
    public sealed record UpdateUserCommand(string id,string? FirstName, string? LastName, IList<string>? Roles) : IRequest<Result<Updated>>;
   
}
