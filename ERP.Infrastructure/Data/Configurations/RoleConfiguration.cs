using ERP.Infrastructure.Identity.Constants;
using ERP.Infrastructure.Identity.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            //default data

            builder.HasData([

                new ApplicationRole
                {
                    Id=DefaultRole.AdminRoleId,
                    Name=DefaultRole.Admin,
                    NormalizedName=DefaultRole.Admin.ToUpper(),
                    ConcurrencyStamp=DefaultRole.AdminRoleConcurrencyStamp,

                },
                new ApplicationRole
                {
                    Id=DefaultRole.MemberRoleId,
                    Name=DefaultRole.Member,
                    NormalizedName=DefaultRole.Member.ToUpper(),
                    ConcurrencyStamp=DefaultRole.MemberRoleConcurrencyStamp,
                    IsDefault=true

                }

                ]);

        }
    }
}
