using ERP.Application.Features.Customer.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Command.CreateCustomer
{
    public sealed record CreateCustomerCommand(
        string name,
        string email,
        string phone,
        string address,
        string city,
        string country,
        string taxid) : IRequest<Result<CustomerDto>>;
   
}
