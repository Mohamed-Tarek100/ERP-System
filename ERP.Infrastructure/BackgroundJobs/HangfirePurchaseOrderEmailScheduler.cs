using ERP.Application.Common.Interfaces;
using ERP.Application.Features.PurchaseOrder.Jobs;
using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.BackgroundJobs
{
    public class HangfirePurchaseOrderEmailScheduler(IBackgroundJobClient jobClient) : IPurchaseOrderEmailScheduler
    {
        private readonly IBackgroundJobClient _jobClient = jobClient;

        public void Enqueue(Guid purchaseOrderId)
        {
            var job = Job.FromExpression<PurchaseOrderJobs>(
               j => j.ExecuteAsync(purchaseOrderId, CancellationToken.None));

            _jobClient.Create(job, new EnqueuedState(HangfireQueues.PurchaseOrders));
        }
    }
}
