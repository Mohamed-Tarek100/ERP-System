using ERP.Application.Features.Customer.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Customer.Mapper
{
    public static class CustomerMapper
    {

        public static CustomerDto ToDto(this ERP.Domain.Features.Customer.Customer entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            return new CustomerDto
            {
                Id = entity.Id,
                TaxID=entity.TaxId,
                Address=entity.Address,
                City=entity.City,
                Country=entity.Country,
                Email=entity.Email,
                Name=entity.Name,
                Phone=entity.Phone

            };

        }

        public static List<CustomerDto> ToDtos(this IEnumerable<ERP.Domain.Features.Customer.Customer> entities)
        {
            return [.. entities.Select(e => e.ToDto())];
        }

    }
}
