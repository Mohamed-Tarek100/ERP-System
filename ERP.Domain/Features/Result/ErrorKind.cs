using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Result
{
    public enum ErrorKind
    {
        Failure,
        Unexpected,
        Validation,
        Conflict,
        NotFound,
        Unauthorized,
        Forbidden,
    }
}
