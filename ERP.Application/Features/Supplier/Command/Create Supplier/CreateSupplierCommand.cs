using ERP.Application.Features.Supplier.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Command.Create_Supplier
{
    public sealed record CreateSupplierCommand (string CompanyName,string ContactName,string Email,string Phone,Guid PaymentTermId)
        : IRequest<Result<SupplierDto>>;
    
}
