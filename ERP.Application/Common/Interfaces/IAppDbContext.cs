using System;
using System.Collections.Generic;
using System.Text;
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
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
        public DbSet<RefreshToken> RefreshTokens { get;  }
        public DbSet<Department> Department { get;  }
        public DbSet<Employee> Employee { get;  }
        public DbSet<Customer> Customer { get;  } 
        public DbSet<Category> Category { get;  }  
        public DbSet<Product> Product { get;  }  
        public DbSet<StockAdjustment> StockAdjustment { get;  }  
        public DbSet<PaymentTerm> PaymentTerm { get;  }  
        public DbSet<Supplier> Supplier { get;  }  
        public DbSet<PurchaseOrder> PurchaseOrder { get;  }  
        public DbSet<PurchaseReceipt> PurchaseReceipt { get;  }  
        public DbSet<Project> Project { get;  }  
        public DbSet<Notification> Notification { get;  }  
       


        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
