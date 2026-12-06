using ERP.Domain.Features.Project;
using ERP.Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("Projects");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).ValueGeneratedNever();

            builder.Property(p => p.Name)
                .IsRequired();
            //.HasMaxLength(200);

            builder.Property(p => p.Description)
                .IsRequired();


            builder.Property(p => p.OwnerId)
                .IsRequired();
               

            builder.Property(p => p.StartDate).IsRequired();
            builder.Property(p => p.DueDate).IsRequired();

            
            builder.Property(p => p.ProjectStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            // Owner -> ApplicationUser (no navigation property in the domain)
            builder.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Project 1 --- * ProjectMember (through the private _members field)
            builder.HasMany(p => p.Members)
                .WithOne()
                .HasForeignKey(m => m.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(p => p.Members)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            // indexes for the list filters: ?status=&ownerId=&search=
            builder.HasIndex(p => p.OwnerId);
            builder.HasIndex(p => p.ProjectStatus);
            builder.HasIndex(p => p.Name);

           
        }
    }
}
