using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Command.ChangePassword
{
    public sealed record ChangePasswordCommand( string oldPassword, string newPassword) : IRequest<Result>;
    
}
