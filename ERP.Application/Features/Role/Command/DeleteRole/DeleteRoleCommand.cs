using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Command.DeleteRole
{
    public sealed record DeleteRoleCommand(string id, CancellationToken CancellationToken):IRequest<Result<Deleted>>;
    
}
