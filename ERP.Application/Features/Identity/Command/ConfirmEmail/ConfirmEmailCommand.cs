using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.ConfirmEmail
{
    public sealed record ConfirmEmailCommand(string UserId, string Code) : IRequest<Result<bool>>;
    
}
