using ERP.Domain.Common;
using ERP.Domain.Features.Product;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Category
{
    public class Category:AuditableEntity
    {
        public string Name { get; private set; }



        // navigation 

        private readonly List<ERP.Domain.Features.Product.Product> _products = new();
        public IReadOnlyCollection<ERP.Domain.Features.Product.Product> Products => _products;


        // for ef core 
        private Category()
        {
        }

        private Category(Guid id , string name):base(id) 
        {
            Name= name;
        }

        public static Result<Category> Create(Guid id, string name)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                return CategoryError.NameRequired;
            }



            return new Category(id, name);
        }

    }
}
