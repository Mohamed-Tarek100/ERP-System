using ERP.Domain.Common;
using ERP.Domain.Features.Customer;
using ERP.Domain.Features.Payment_Terms;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace ERP.Domain.Features.Supplier
{
    public class Supplier:AuditableEntity
    {
        public string CompanyName { get; private set; }
        public string ContactName { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }

        // soft delete 
        public bool IsDeleted { get; set; } = false;

        // navigation for payment term

        public Guid PaymentTermId { get; private set; }
        public PaymentTerm PaymentTerm { get; set; }



        // navigation for PurchaseOrder
        private readonly List<ERP.Domain.Features.PurchaseOrder.PurchaseOrder> _purchaseOrders = new();
        public IReadOnlyCollection<ERP.Domain.Features.PurchaseOrder.PurchaseOrder> purchaseOrders => _purchaseOrders;


        private Supplier()
        {
             
        }

        private Supplier(Guid id,string companyname,string contactname,string email,string phone,Guid paymenttermid):base(id)
        {
            CompanyName= companyname;
            ContactName= contactname;
            Email= email;
            Phone= phone;
            PaymentTermId= paymenttermid;
        }

        public static Result<Supplier> Create(Guid id, string companyname, string contactname, string email, string phone,Guid paymenttermid)
        {
            //b,b,b,b,b,b,bb,

            if(string.IsNullOrWhiteSpace(companyname))
            {
                return SupplierError.CompanyNameRequired;
            }

            if(string.IsNullOrWhiteSpace(contactname))
            {
                return SupplierError.ContactNameRequired;
            }
            if(string.IsNullOrWhiteSpace(email))
            {
                return SupplierError.EmailRequired;
            }

            try
            {
                _ = new MailAddress(email);
            }
            catch
            {
                return SupplierError.EmailInvalid;//.InvalidEmail;
            }
            if(string.IsNullOrWhiteSpace(phone))
            {
                return SupplierError.PhoneRequired;
            }

            if(paymenttermid==Guid.Empty)
            {
                return SupplierError.PaymentTermRequired;
            }

            return new  Supplier (id,companyname,contactname,email,phone,paymenttermid);

        }


        public Result<Updated> Update(
    string? companyName,
    string? contactName,
    string? email,
    string? phone,
    Guid? paymentTermId)
        {
            var newCompanyName = companyName?.Trim();
            var newContactName = contactName?.Trim();
            var newEmail = email?.Trim();
            var newPhone = phone?.Trim();

            if (companyName is not null &&
                string.IsNullOrWhiteSpace(newCompanyName))
                return SupplierError.CompanyNameRequired;

            if (contactName is not null &&
                string.IsNullOrWhiteSpace(newContactName))
                return SupplierError.ContactNameRequired;

            if (email is not null &&
                string.IsNullOrWhiteSpace(newEmail))
                return SupplierError.EmailRequired;

            if (phone is not null &&
                string.IsNullOrWhiteSpace(newPhone))
                return SupplierError.PhoneRequired;

            if (paymentTermId.HasValue &&
                paymentTermId.Value == Guid.Empty)
                return SupplierError.PaymentTermRequired;

            if (companyName is not null)
                CompanyName = newCompanyName!;

            if (contactName is not null)
                ContactName = newContactName!;

            if (email is not null)
                Email = newEmail!;

            if (phone is not null)
                Phone = newPhone!;

            if (paymentTermId.HasValue)
                PaymentTermId = paymentTermId.Value;

            return Result.Result.Updated;
        }


        public void Delete()
        {
            IsDeleted = true; 
        }



    }
}
