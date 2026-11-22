using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.ResetPassword
{
    public sealed record ResetPasswordCommand(string email, string code, string newPassword):IRequest<Result>;
    
}
