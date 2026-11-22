using ERP.Domain.Features.Employee;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(x => x.Id)
               .IsClustered(false);

            builder.Property(x => x.FirstName)
                   .IsRequired();



            builder.Property(x => x.LastName)
                   .IsRequired()
                   ;

            builder.Property(x => x.Email)
                   .IsRequired();


            builder.Property(x => x.Phone)
                   .IsRequired();


            builder.Property(x => x.Position)
                   .IsRequired();
                   

            builder.Property(x => x.Salary)
                   .HasPrecision(18, 2);

            builder.Property(x => x.hireDate)
                   .IsRequired();

            builder.Property(x => x.DepartmentId)
                   .IsRequired();

            builder.HasIndex(x => x.Email)
       .IsUnique()
       .HasFilter("[IsDeleted] = 0");   

            builder.HasOne(x => x.Department)
                .WithMany(x => x.Employees)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
