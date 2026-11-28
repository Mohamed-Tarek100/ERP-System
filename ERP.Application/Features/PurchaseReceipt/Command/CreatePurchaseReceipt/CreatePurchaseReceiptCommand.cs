using ERP.Abstractions.Responses;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseReceipt.Command.CreatePurchaseReceipt
{
    public sealed record CreatePurchaseReceiptCommand(Guid PurchaseOrderId,string ? Notes ,List<CreateReceiptLineCommand> ReceiptLines) : IRequest<Result<PurchaseReceiptResponses>>;

    public sealed record CreateReceiptLineCommand(Guid ProductId,int ReceivedQuantity);//data )
    
}
