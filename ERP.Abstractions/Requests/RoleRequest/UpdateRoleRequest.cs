using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Abstractions.Requests.RoleRequest
{
    public class UpdateRoleRequest
    {
        public string Id { get; set; }
        public string? Name { get; set; } 

        public IList<string> ?Permissions { get; set; } 
    }
}
