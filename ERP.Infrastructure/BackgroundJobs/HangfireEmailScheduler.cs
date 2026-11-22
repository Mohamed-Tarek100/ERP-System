using ERP.Application.Common.Interfaces;
using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.BackgroundJobs
{
    public class HangfireEmailScheduler(IBackgroundJobClient jobClient) : IEmailJobScheduler
    {
        private readonly IBackgroundJobClient _jobClient = jobClient;

        public void EnqueueConfirmationEmail(string userId, string code)
        {
            var job = Job.FromExpression<EmailJobs>(j => j.SendConfirmationEmailAsync(userId, code));

            _jobClient.Create(job, new EnqueuedState( HangfireQueues.Emails));

        }
    }
}
