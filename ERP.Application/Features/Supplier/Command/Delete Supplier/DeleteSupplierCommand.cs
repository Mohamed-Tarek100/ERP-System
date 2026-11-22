using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Command.Delete_Supplier
{
    public sealed record DeleteSupplierCommand(Guid id) : IRequest<Result<Deleted>>
    ;
}
