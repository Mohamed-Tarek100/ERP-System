using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Common.Models
{
    public record EmailAttachment(
        string FileName,
        byte[] Content,
        string ContentType = "application/octet-stream");
}
