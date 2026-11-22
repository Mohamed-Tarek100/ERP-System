using ERP.Domain.Features.Department;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        private static readonly Guid ITId = Guid.Parse("653d5f53-7827-41cd-b4c2-c137a9b33a02");
        private static readonly Guid HRId = Guid.Parse("bbbfd6e0-16b9-46ea-acb3-47bf2ea7c6b3");
        private static readonly Guid FinanceId = Guid.Parse("81071dd2-f035-4abb-ae2f-900d5f078c7a");
        private static readonly DateTimeOffset SeedDate =
        new DateTimeOffset(2026, 10, 4, 21, 56, 0, TimeSpan.Zero);
        public void Configure(EntityTypeBuilder<Department> builder)
        {


            builder.HasKey(x => x.Id).IsClustered(false);

            //builder.HasMany(x => x.Employees)
            //    .WithOne(x => x.Department)
            //    .HasForeignKey(x => x.DepartmentId)
            //    .OnDelete(DeleteBehavior.Restrict);
            



            // Data Seed 


            builder.HasData(
          Seed(ITId, "IT"),
          Seed(HRId, "HR"),
          Seed(FinanceId, "Finance"));

        }

        private static Department Seed(Guid id, string name)
        {
            var result = Department.Create(id, name);

            if (!result.IsSuccess)
                throw new InvalidOperationException(
                    $"Invalid seed data for Department '{name}': {result.Errors.FirstOrDefault()}");

            var department = result.Value;
            department.CreatedAtUtc = SeedDate;
            department.LastModifiedUtc = SeedDate;
            department.CreatedBy = "System";
            department.LastModifiedBy = "System";

            return department;
        }
    }
}
