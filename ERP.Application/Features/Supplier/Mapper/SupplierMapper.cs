using ERP.Application.Features.Supplier.Dto;
using ERP.Domain.Features.Supplier;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Supplier.Mapper
{
    public static class SupplierMapper
    {

        public static SupplierDto ToDto(this ERP.Domain.Features.Supplier.Supplier entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            return new SupplierDto
            {
                Id = entity.Id,
                CompanyName = entity.CompanyName,
                ContactName = entity.ContactName,
                Email = entity.Email,
                Phone = entity.Phone,
                PaymentTermId = entity.PaymentTermId,
                PaymentTermName = entity.PaymentTerm.Name
            };
        }

    }
}
