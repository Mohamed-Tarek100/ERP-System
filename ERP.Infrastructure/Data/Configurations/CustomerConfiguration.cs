using ERP.Domain.Features.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {

            builder.HasKey(x => x.Id)
              .IsClustered(false);

            builder.Property(x => x.Name)
                   .IsRequired(); 

            builder.Property(x => x.Email)
                   .IsRequired();

            builder.Property(x => x.Phone)
                   .IsRequired();

            builder.Property(x => x.Address)
                   .IsRequired();

            builder.Property(x => x.City)
                   .IsRequired();

            builder.Property(x => x.Country)
                   .IsRequired();

            builder.Property(x => x.TaxId)
                   .IsRequired();

            builder.HasIndex(x => x.Email)
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0"); 

            builder.HasIndex(x => x.TaxId)
                   .IsUnique();
        }
    }
}
