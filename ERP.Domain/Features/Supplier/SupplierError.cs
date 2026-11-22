using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Supplier
{
    public class SupplierError
    {
        public static readonly Error CompanyNameRequired = Error.Validation("Company Name.Required", " Company Name is Required");
        public static readonly Error ContactNameRequired = Error.Validation("Contact Name.Required", " Contact Name is Required");
        public static readonly Error EmailRequired = Error.Validation("Email.Required", "Email is Required");
        public static readonly Error PhoneRequired = Error.Validation("Phone.Required", "Phone is Required");
        public static readonly Error PaymentTermRequired = Error.Validation("PaymentTerm.Required", "Payment Term is Required");
        public static readonly Error EmailInvalid = Error.Validation("Email.invlid", "email is invalid");
    }
}
