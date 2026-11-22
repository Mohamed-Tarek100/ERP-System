using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Identity.Command.ResendConfirmationEmail
{
    public sealed record ResendConfirmatiomEmailCommand(string Email) : IRequest<Result<bool>>;
    
}
