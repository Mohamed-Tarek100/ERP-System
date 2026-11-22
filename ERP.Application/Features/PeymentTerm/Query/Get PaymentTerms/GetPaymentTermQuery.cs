using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Features.PeymentTerm.Dto;
using ERP.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.PeymentTerm.Query.Get_PaymentTerms
{
    public sealed record GetPaymentTermQuery : ICachedQuery<Result<List<PaymentTermDtoDropdown>>>
    {
        public string CacheKey => "paymentterm";

        public string[] Tags =>["paymentterm"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
