using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Payment_Terms
{
    public static class PaymentTermError
    {
        public static readonly Error NameRequired = Error.Validation("Name.Required", "Name is Required");
        public static readonly Error IdRequired = Error.Validation("Id.Required", "ID is Required");
        public static readonly Error InvalidDueDays = Error.Validation("Due Days. invalid", "Due Days must be more than zeroo");
        public static readonly Error InvalidDiscountConfiguration = Error.Validation("PaymentTerm. invalid", "Discount Day and Discount Percent is required togther");
        public static readonly Error InvalidDiscountDays = Error.Validation("Discount Days. invalid", "Discount Day is invalid");
        public static readonly Error InvalidDiscountPercent = Error.Validation("Discount Percent. invalid", "Discount Percent is invalid");
    }
}
