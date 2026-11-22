using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Identity.AuthorizationFilters
{
    public class HasPermissionAttribute(string permission):AuthorizeAttribute(permission)
    {
    }
}
