using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.BackgroundJobs
{
    public static class HangfireQueues
    {

        public const string PurchaseOrders = "purchaseorders";
        public const string Emails = "emails";
        public const string Default = "default";

        
        public static readonly string[] All = [PurchaseOrders, Emails, Default];

    }
}
