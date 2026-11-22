using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Abstractions.Requests.RoleRequest
{
    public class CreateRoleRquest
    {
        public string Name { get; set; } = string.Empty;

        public IList<string> Permissions { get; set; } = [];
    }
}
