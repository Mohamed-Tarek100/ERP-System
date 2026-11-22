using ERP.Abstractions.Requests.CustomerRequest;
using ERP.Application.Features.Customer.Command.CreateCustomer;
using ERP.Application.Features.Customer.Command.DeleteCustomer;
using ERP.Application.Features.Customer.Command.UpdateCustomer;
using ERP.Application.Features.Customer.Query.GetCustomerById;
using ERP.Application.Features.Customer.Query.GetCustomers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Api.Controllers
{
    [Route("customers")]
    [Authorize]
    public class CustomerController(ISender sender) : ApiController
    {
        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateCustomerCommand(request.Name, request.Email, request.Phone, request.Address, request.City, request.Country, request.TaxId);

            var result = await sender.Send(command, cancellationToken);
            return result.Match(x => Ok(x), Problem);

        }

        [HttpGet("{id:guid}")]
        [ResponseCache(Duration = 60)]
        public async Task<IActionResult> GetCustomer([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var query = new GetCustomerByIdQuery(id);

            var result = await sender.Send(query, cancellationToken);
            return result.Match(x => Ok(x), Problem);

        }

        [HttpGet]
        [ResponseCache(Duration = 60)]
        public async Task<IActionResult> GetCustomer([FromQuery] int page, [FromQuery] int pageSize, CancellationToken cancellationToken)
        {
            var query = new GetCustomersQuery(page, pageSize);

            var result = await sender.Send(query, cancellationToken);
            return result.Match(x => Ok(x), Problem);

        }

        [HttpDelete("{id:guid}")]

        public async Task<IActionResult> DeleteCustomer([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteCustomerCommand(id);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(_ => NoContent(), Problem);
        }


        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> UpdateCustomer([FromRoute]Guid id,[FromBody]UpdateCustomerRequest request,CancellationToken cancellationToken)
        {
            var command = new UpdateCustomerCommand(id,request.Name,request.Email,request.Phone,request.Address,request.City,request.Country,request.TaxId);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(_=>NoContent(), Problem);

        }




    }
}
