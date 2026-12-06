using ERP.Domain.Features.Project;
using ERP.Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Data.Configurations
{
    public class Taskconfiguration : IEntityTypeConfiguration<Domain.Features.Task.Task>
    {
        public void Configure(EntityTypeBuilder<Domain.Features.Task.Task> builder)
        {
            builder.ToTable("Tasks");

            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).ValueGeneratedNever();

            builder.Property(t => t.Title)
                .IsRequired()
               ;

            builder.Property(t => t.Description)
                .IsRequired()
                ;

           

            builder.Property(t => t.Priority)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(t => t.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(t => t.DueDate).IsRequired();

           
            builder.HasOne<Project>()
                .WithMany()
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Restrict); // active tasks are blocked by the handler before delete

            // Task -> Assignee
            builder.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(t => t.AssigneeId)
                .OnDelete(DeleteBehavior.Restrict);

            
            builder.HasMany(t => t.Comments)
                .WithOne()
                .HasForeignKey(c => c.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(t => t.Comments)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            
            builder.HasIndex(t => t.ProjectId);
            builder.HasIndex(t => t.AssigneeId);
            builder.HasIndex(t => t.Status);
            builder.HasIndex(t => t.Priority);
            builder.HasIndex(t => t.DueDate);

        }
    }
}
