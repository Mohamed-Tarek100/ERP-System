using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface IPhoneValidator
    {
        bool IsValid(string phone, string defaultRegion = "EG");
        string? ToE164(string phone, string defaultRegion = "EG");
    }
}
