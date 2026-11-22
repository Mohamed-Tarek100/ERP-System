using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface IEmailJobScheduler
    {
        void EnqueueConfirmationEmail(string userId, string code);
    }
}
