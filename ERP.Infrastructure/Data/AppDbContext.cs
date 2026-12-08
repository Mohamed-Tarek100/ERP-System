using ERP.Application.Common.Interfaces;
using ERP.Domain.Common;
using ERP.Domain.Features.Category;
using ERP.Domain.Features.Customer;
using ERP.Domain.Features.Department;
using ERP.Domain.Features.Employee;
using ERP.Domain.Features.Identity;
using ERP.Domain.Features.Notification;
using ERP.Domain.Features.Payment_Terms;
using ERP.Domain.Features.Product;
using ERP.Domain.Features.Project;
using ERP.Domain.Features.PurchaseOrder;
using ERP.Domain.Features.PurchaseReceipt;
using ERP.Domain.Features.Supplier;
using ERP.Infrastructure.Identity.Models;
using MediatR;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options, IMediator mediator) : IdentityDbContext<AppUser,ApplicationRole,string>(options), IAppDbContext
    {
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<Department> Department => Set<Department>();
        public DbSet<Employee> Employee => Set<Employee>();
        public DbSet<Customer> Customer => Set<Customer>();
        public DbSet<Category> Category => Set<Category>();
        public DbSet<Product> Product => Set<Product>();
        public DbSet<StockAdjustment> StockAdjustment => Set<StockAdjustment>();
        public DbSet<PaymentTerm> PaymentTerm => Set<PaymentTerm>();
        public DbSet<Supplier> Supplier => Set<Supplier>();
        public DbSet<PurchaseOrder> PurchaseOrder => Set<PurchaseOrder>();
        public DbSet<PurchaseReceipt> PurchaseReceipt => Set<PurchaseReceipt>();
        public DbSet<Project> Project => Set<Project>();
        public DbSet<Notification> Notification => Set<Notification>();

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {

            await DispatchDomainEventsAsync(cancellationToken);

            return await base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }


        private async Task DispatchDomainEventsAsync(CancellationToken cancellationToken)
        {
            var domainEntities = ChangeTracker.Entries()
                .Where(e => e.Entity is Entity baseEntity && baseEntity.DomainEvents.Count != 0)
                .Select(e => (Entity)e.Entity)
                .ToList();

            var domainEvents = domainEntities
    .SelectMany(e => e.DomainEvents)
    .ToList();

            
            foreach (var entity in domainEntities)
            {
                entity.ClearDomainEvents();
            }

            
            foreach (var domainEvent in domainEvents)
            {
                await mediator.Publish(domainEvent, cancellationToken);
            }
        }


    }
}
