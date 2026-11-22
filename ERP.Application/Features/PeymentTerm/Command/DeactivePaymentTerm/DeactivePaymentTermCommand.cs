using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PeymentTerm.Command.DeactivePaymentTerm
{
    public sealed record DeactivePaymentTermCommand(Guid Id) : IRequest<Result<Updated>>;
    
}
