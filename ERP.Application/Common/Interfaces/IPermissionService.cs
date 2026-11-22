using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Interfaces
{
    public interface IPermissionService
    {
        Task<IList<string>> GetPermissionsAsync( IEnumerable<string> roles,CancellationToken ct = default);
    }
}
