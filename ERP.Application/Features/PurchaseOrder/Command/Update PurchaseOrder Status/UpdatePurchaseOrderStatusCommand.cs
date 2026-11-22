using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Command.Update_PurchaseOrder_Status
{
    public sealed record UpdatePurchaseOrderStatusCommand(Guid Id, string Status) : IRequest<Result<Updated>>;
    
}
