using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Command.Update_Purchase_Order
{
    public sealed record UpdatePurchaseOrderCommand(Guid Id,
    Guid SupplierId,
    DateOnly ExpectedDelivery,
    List<UpdatePurchaseOrderLineCommand> Lines) : IRequest<Result<Updated>>;

    public sealed record UpdatePurchaseOrderLineCommand(
    Guid ProductId,
    int Quantity,
    decimal UnitCost);



}
