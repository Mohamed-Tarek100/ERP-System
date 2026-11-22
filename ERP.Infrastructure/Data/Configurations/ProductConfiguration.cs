using ERP.Domain.Features.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id).IsClustered(false);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.HasIndex(x => x.Name).IsUnique();
            builder.HasIndex(x => x.Sku).IsUnique();

            

            builder.Property(x => x.CategoryId).IsRequired(false);// nullable 

            builder.HasMany(p => p.StockAdjustments)
    .WithOne(a => a.Product)
    .HasForeignKey(a => a.ProductId)
    .IsRequired(false)
    .OnDelete(DeleteBehavior.SetNull);

            builder.Navigation(p => p.StockAdjustments)
                .UsePropertyAccessMode(PropertyAccessMode.Field);




        }
    }
}
