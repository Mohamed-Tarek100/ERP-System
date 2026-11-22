using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PeymentTerm.Dto
{
    public class PaymentTermDto
    {
        public Guid Id { get; set; }
        public  string  Name { get; set; }

        public int DueDays { get; set; }

        public int? DiscountDays { get; set; }

        public decimal? DiscountPercent   { get; set; } 
    }
    

}
