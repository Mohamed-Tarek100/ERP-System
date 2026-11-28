using ERP.Domain.Features.PurchaseReceipt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using static QuestPDF.Helpers.Colors;

namespace ERP.Infrastructure.Data.Configurations
{
    public class PurchaseReceiptConfiguration : IEntityTypeConfiguration<PurchaseReceipt>
    {
        public void Configure(EntityTypeBuilder<PurchaseReceipt> builder)
        {
            builder.ToTable("PurchaseReceipts");

            builder.HasKey(x => x.Id).IsClustered(false);

            builder.Property(x => x.Id)
           .ValueGeneratedNever();

            builder.Property(x => x.ReceiptNumber)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(x => x.ReceiptNumber)
                .IsUnique();

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(x => x.TotalAmount)
           .HasPrecision(18, 2);

            builder.Property(x => x.Notes)
                .HasMaxLength(500);

            builder.HasOne<ERP.Domain.Features.PurchaseOrder.PurchaseOrder>()
                .WithMany()
                .HasForeignKey(x=>x.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.OwnsMany(x => x.Lines, LineConfig =>
            {
                LineConfig.ToTable("PurchaseReceiptLines");

                LineConfig.WithOwner()
                .HasForeignKey(x => x.ReceiptId);

                LineConfig.Property(x => x.PurchaseOrderLineNumber)
                .ValueGeneratedNever();

                LineConfig.HasKey(x => new
                {
                    x.ReceiptId,
                    x.PurchaseOrderLineNumber
                });

                LineConfig.Property(x => x.QuantityReceived)
               .IsRequired();

                LineConfig.Property(x => x.UnitCost)
                    .HasPrecision(18, 2);

                LineConfig.Ignore(x => x.LineTotal);

            });

            builder.Navigation(x => x.Lines)
           .UsePropertyAccessMode(PropertyAccessMode.Field);



        }
    }
}
