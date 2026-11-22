using ERP.Domain.Common;
using ERP.Domain.Features.Product;
using ERP.Domain.Features.Result;
using ERP.Domain.Features.Supplier;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Payment_Terms
{
    public class PaymentTerm:AuditableEntity
    {
        public string Name { get; private set; } = null!;

        public int DueDays { get; private set; }

        public int? DiscountDays { get; private set; }

        public decimal? DiscountPercent { get; private set; }

        public bool IsActive { get; private set; } = true;


        // navigation for supplier
        private readonly List<ERP.Domain.Features.Supplier.Supplier> _suppliers = [];
        public IReadOnlyCollection<ERP.Domain.Features.Supplier.Supplier> Suppliers
            => _suppliers.AsReadOnly();







        private PaymentTerm()
        {
            
        }

        private PaymentTerm(Guid id,string name,int duedays,int? discountdays,decimal? discountpercent):base(id) 
        {
            Name = name;
            DueDays= duedays;
            DiscountDays=discountdays;
            DiscountPercent = discountpercent;

            
        }


        public static Result<PaymentTerm> Create(Guid id,string name,int dueDays,int? discountDays = null,decimal? discountPercent = null)
        {
            if (id == Guid.Empty)
                return PaymentTermError.IdRequired;

            if (string.IsNullOrWhiteSpace(name))
                return PaymentTermError.NameRequired;

            if (dueDays < 0)
                return PaymentTermError.InvalidDueDays;

            if (discountDays.HasValue != discountPercent.HasValue)
                return PaymentTermError.InvalidDiscountConfiguration;

            if (discountDays.HasValue)
            {
                if (discountDays.Value < 0 ||
                    discountDays.Value > dueDays)
                {
                    return PaymentTermError.InvalidDiscountDays;
                }

                if (discountPercent!.Value <= 0 ||
                    discountPercent.Value >= 100)
                {
                    return PaymentTermError.InvalidDiscountPercent;
                }
            }

            return new PaymentTerm(
                id,
                name.Trim(),
                dueDays,
                discountDays,
                discountPercent);
        }

        public void Deactive()
        {
            IsActive=false;
        }


    }
}
