using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Dto
{
    public class SupplierDto
    {
        public Guid Id { get; set; }
        public string CompanyName { get; set; }
        public string ContactName { get; set; }

        public string  Email { get; set; }
        public string  Phone { get; set; }

        public Guid PaymentTermId { get; set; }
        public string PaymentTermName { get; set; }
    }
}
