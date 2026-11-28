using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PurchaseReceipt.Command.ConfirmPurchaseReceipt
{
    public sealed record ConfirmPurchaseReceiptCommand(Guid ReceiptId) : IRequest<Result>;
   
}
