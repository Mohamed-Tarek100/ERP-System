using ERP.Abstractions.Responses.Purchase_Order;
using ERP.Application.Features.PurchaseOrder.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseOrder.Command.Create_PurchaseOrder
{
    public record CreatePurchaseOrderCommand( 
    Guid SupplierId,
    DateOnly ExpectedDelivery,
    List<CreatePurchaseOrderLineCommand> Lines
) : IRequest<Result<CreatePurchaseOrderResponse>>;

    public record CreatePurchaseOrderLineCommand(
        Guid ProductId,
        int Quantity,
        decimal UnitCost
    );

}
