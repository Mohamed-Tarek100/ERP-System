using ERP.Application.Features.PeymentTerm.Dto;
using ERP.Domain.Features.Payment_Terms;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PeymentTerm.Mapper
{
    public static class PaymentTermMapper
    {

        public static PaymentTermDto ToDto(this ERP.Domain.Features.Payment_Terms.PaymentTerm entity)
        {
            ArgumentNullException.ThrowIfNull(entity);


            return new PaymentTermDto
            {
                Id = entity.Id,
                Name = entity.Name,
                DueDays = entity.DueDays,
                DiscountDays = entity.DiscountDays,
                DiscountPercent = entity.DiscountPercent
            };

        }


        public static List<PaymentTermDto> ToDtos(this IEnumerable<PaymentTerm>entities)
        {
            return [.. entities.Select(x => x.ToDto())];
        }

    }
}
