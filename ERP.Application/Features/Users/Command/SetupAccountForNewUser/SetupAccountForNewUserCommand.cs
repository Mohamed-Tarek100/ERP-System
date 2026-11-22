using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.SetupAccountForNewUser
{
    public sealed record SetupAccountForNewUserCommand(string email, string password, string code):IRequest<Result>;
    
}
