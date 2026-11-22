using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Identity.Models
{
    public class ApplicationRole:IdentityRole
    {
        public bool IsDefault { get; set;  }

        public bool IsDeleted { get; set; }
    }
}
