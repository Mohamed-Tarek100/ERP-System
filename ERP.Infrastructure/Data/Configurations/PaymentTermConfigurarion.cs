using ERP.Domain.Features.Payment_Terms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class PaymentTermConfigurarion : IEntityTypeConfiguration<PaymentTerm>
    {
        public void Configure(EntityTypeBuilder<PaymentTerm> builder)
        {
            builder.HasKey(x => x.Id).IsClustered(false);

            builder.Property(x => x.Name)
                .IsRequired()
                ;

            builder.HasIndex(x => x.Name)
                .IsUnique();

            builder.Property(x => x.DiscountPercent)
                .HasPrecision(5, 2);

            builder.HasMany(x => x.Suppliers)
                .WithOne(x => x.PaymentTerm)
                .HasForeignKey(x => x.PaymentTermId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(p => p.Suppliers)
               .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
