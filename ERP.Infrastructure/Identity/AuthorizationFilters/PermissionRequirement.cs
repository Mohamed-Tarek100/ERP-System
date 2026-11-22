using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Identity.AuthorizationFilters
{
    public class PermissionRequirement(string permission):IAuthorizationRequirement
    {
        public string Permission { get; } = permission;
    }
}
