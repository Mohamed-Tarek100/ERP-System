using ERP.Application.Features.PeymentTerm.Command.CreatePaymentTerm;
using ERP.Application.Features.PeymentTerm.Command.DeactivePaymentTerm;
using ERP.Application.Features.PeymentTerm.Query.Get_PaymentTerms;
using ERP.Infrastructure.Identity.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Api.Controllers
{

    [Route("PaymentTerms")]
    [Authorize(Roles =DefaultRole.Admin)]
    public class PaymentTermController(ISender sender):ApiController
    {
        [HttpPost]
        public async Task<IActionResult>CreatePayment([FromBody]CreatePaymentTermCommand request,CancellationToken cancellationToken)
        {
            var command = new CreatePaymentTermCommand(request.Name, request.DueDays, request.DiscountDays, request.DiscountPercent);
            var result =await  sender.Send(command, cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }
        [HttpGet]
        public async Task<IActionResult>GetPaymentTerms(CancellationToken cancellationToken)
        {
            var query = new GetPaymentTermQuery();
            var result =await  sender.Send(query, cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }
        [HttpPatch("{id:guid}/Deactive")]
        public async Task<IActionResult>DeactivePaymentTerms([FromRoute] Guid id ,CancellationToken cancellationToken)
        {
            var command = new DeactivePaymentTermCommand(id);
            var result =await  sender.Send(command, cancellationToken);

            return result.Match(_=>NoContent(), Problem);
        }

    }
}
