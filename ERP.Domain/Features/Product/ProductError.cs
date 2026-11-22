using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Product
{
    public static class ProductError
    {

        public static readonly Error NameRequired = Error.Validation("Name.Required", " Name Required");
        public static readonly Error SkuRequired = Error.Validation("Sku.Required", " Sku is Required");
        public static readonly Error InvalidInput = Error.Validation("invalid field", " must be more than zerooooo");


    }
}
