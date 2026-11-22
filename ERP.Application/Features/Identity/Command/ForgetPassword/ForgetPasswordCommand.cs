using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.ForgetPassword
{
    public sealed record ForgetPasswordCommand(string email):IRequest<Result>;
   
}
