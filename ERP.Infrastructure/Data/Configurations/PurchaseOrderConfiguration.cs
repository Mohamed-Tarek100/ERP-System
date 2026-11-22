using ERP.Domain.Features.PurchaseOrder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
        {
            builder.HasKey(x => x.Id).IsClustered(false);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Total)
                  .HasPrecision(18, 2);


            builder.Property(x => x.Status)
                .HasConversion<string>()
                ;


            builder.OwnsMany(x => x.Lines, item =>
            {
                item.WithOwner().HasForeignKey(s => s.PurchaseOrderId);

                item.HasKey(x => new { x.PurchaseOrderId, x.LineNumber });
                item.Property(x => x.LineNumber)
        .ValueGeneratedNever();

                item.HasOne(l => l.Product)
     .WithMany( )                           
     .HasForeignKey(l => l.ProductId)
     .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Navigation(x => x.Lines)
       .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
