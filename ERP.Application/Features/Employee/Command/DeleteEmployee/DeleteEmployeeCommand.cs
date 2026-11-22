using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Employee.Command.DeleteEmployee
{
    public sealed record DeleteEmployeeCommand(Guid id) : IRequest<Result<Deleted>>;  
   
}
