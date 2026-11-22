using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Product
{
    public static class StockAdjustmentError
    {

        public static readonly Error ProductIdRequired = Error.Validation("Id.Required", " Product id is Required");
        public static readonly Error ReasonRequired = Error.Validation("Reason.Required", " Reason  is Required");
        public static readonly Error InsufficientStock = Error.Validation("Stock.invalid", "Stock Must not be laess than zerooo");
    }
}
