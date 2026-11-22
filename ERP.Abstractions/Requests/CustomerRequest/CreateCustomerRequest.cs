using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Abstractions.Requests.CustomerRequest
{
    public sealed record CreateCustomerRequest(
     string Name,
     string Email,
     string Phone,
     string Address,
     string City,
     string Country,
     string TaxId
 );
}
