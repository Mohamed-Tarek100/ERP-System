using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public  interface IEmailBodyBuilder
    {
        public string GenerateEmailBody(string template, Dictionary<string, string> templateModel);


    }
}
