using ERP.Domain.Features.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface IPurchaseOrderPdfGenerator
    {
        byte[] Generate(PurchaseOrder purchaseOrder);
    }
}
