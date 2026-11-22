using ERP.Domain.Features.Supplier;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.HasKey(x => x.Id).IsClustered(false);

            builder.HasIndex(x => x.CompanyName)
                .IsUnique(true);

            builder.HasMany(x=>x.purchaseOrders)
                .WithOne(x=>x.Supplier)
                .HasForeignKey(x=>x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(i => i.purchaseOrders)
           .UsePropertyAccessMode(PropertyAccessMode.Field);



        }
    }
}
