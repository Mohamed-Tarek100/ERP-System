using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Command.DeleteCustomer
{
    public record DeleteCustomerCommand(
     Guid Id
 ) : IRequest<Result<Deleted>>;
}
