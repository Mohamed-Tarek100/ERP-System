using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface IPurchaseOrderEmailScheduler
    {
        void Enqueue(Guid purchaseOrderId);

    }
}
