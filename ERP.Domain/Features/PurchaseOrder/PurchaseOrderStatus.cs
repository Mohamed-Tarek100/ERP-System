using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.PurchaseOrder
{
    public enum  PurchaseOrderStatus
    {
        Pending=0,

        Recieved=1,
        Cancelled=2,
        PartiallyReceived=3 


    }
}
