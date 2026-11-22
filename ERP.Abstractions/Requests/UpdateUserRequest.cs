using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Abstractions.Requests
{
    public class UpdateUserRequest
    {
        public string ?FirstName { get; set; }
        public string ?LastName { get; set; }

        public IList<string>? Roles { get; set; }
    }
}
