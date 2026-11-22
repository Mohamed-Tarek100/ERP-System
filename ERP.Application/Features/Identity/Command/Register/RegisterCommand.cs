using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.Register
{
    public sealed record RegisterCommand(string Email, string Password, string FirstName, string LastName):IRequest<Result<bool>>;
    
}
