using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Abstractions.Requests.CustomerRequest
{
    public sealed record UpdateCustomerRequest
    {
        public string? Name { get; init; }
        public string? Email { get; init; }
        public string? Phone { get; init; }
        public string? Address { get; init; }
        public string? City { get; init; }
        public string? Country { get; init; }
        public string? TaxId { get; init; }
    }
}
