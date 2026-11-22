using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Category
{
    public class CategoryError
    {
        public static readonly Error NameRequired = Error.Validation("Name.Required", "Name is Required");
    }
}
