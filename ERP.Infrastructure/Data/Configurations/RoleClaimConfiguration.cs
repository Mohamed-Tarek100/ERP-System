using ERP.Abstractions.Constants;
using ERP.Infrastructure.Identity.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class RoleClaimConfiguration : IEntityTypeConfiguration<IdentityRoleClaim<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityRoleClaim<string>> builder)
        {
            

            // default data 

            var permissions= Permissions.GetAllPermissions();
            var adminClaims = new List<IdentityRoleClaim<string>>();

            for(int i=0;i<permissions.Count;i++)
            {
                adminClaims.Add(new IdentityRoleClaim<string>
                {
                    Id=i+1,
                    ClaimType = Permissions.Type,
                    ClaimValue=permissions[i],
                    RoleId=DefaultRole.AdminRoleId
                });

            }

            builder.HasData(adminClaims);
        }
    }
}
