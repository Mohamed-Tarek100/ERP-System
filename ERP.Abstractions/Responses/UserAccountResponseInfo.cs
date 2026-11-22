using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Abstractions.Responses
{
    public class UserAccountResponseInfo
    {
        public string UserId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }
        public string Email { get; set; }

        public IList<string> Roles { get; set; } 
    }
}
