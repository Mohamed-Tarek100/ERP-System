using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Customer
{
    public static class CustomerError
    {
        public static readonly Error FirstNameRequired = Error.Validation("Name.Required", "Name is Required");
        public static readonly Error EmailRequired = Error.Validation("Email.Required", "email is Required");
        public static readonly Error AddressRequired = Error.Validation("Address.Required", "Address is Required");
        public static readonly Error CityRequired = Error.Validation("City.Required", "City is Required");
        public static readonly Error CountryRequired = Error.Validation("Country.Required", "Country is Required");
        public static readonly Error TaxIdRequired = Error.Validation("TaxId.Required", "TaxId is Required");
        public static readonly Error PhoneRequired = Error.Validation("Phone.Required", "Phone is Required");
        public static readonly Error InvalidEmail = Error.Validation("Email . Wrong", "Email is Invalid");
        public static readonly Error InvalidPhone = Error.Validation("Phone . Wrong", "Phone is Invalid");
    }
}
