using ERP.Application.Features.Supplier.Command.Create_Supplier;
using ERP.Application.Features.Supplier.Command.Delete_Supplier;
using ERP.Application.Features.Supplier.Command.Update_Supplier;
using ERP.Application.Features.Supplier.Query.Get_Supplier_ById;
using ERP.Application.Features.Supplier.Query.Get_Suppliers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Api.Controllers
{

    [Route("suppliers")]
    [Authorize]
    public class SupplierController(ISender sender):ApiController
    {
        [HttpPost("/new")]
        public async Task<IActionResult>CreateSupplier(CreateSupplierCommand request,CancellationToken cancellationToken)
        {
            var command = new CreateSupplierCommand(request.CompanyName, request.ContactName, request.Email, request.Phone, request.PaymentTermId);
            var result = await sender.Send(command, cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }


        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> UpdateSupplier([FromRoute]Guid id,[FromBody]UpdateSupplierCommand request,CancellationToken cancellationToken)
        {
            var command = new UpdateSupplierCommand(id, request.CompanyName, request.ContactName, request.Email, request.Phone, request.PaymentTermId);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(_=>NoContent(),Problem);
        }


        [HttpGet]
        public async Task<IActionResult> GetSuppliers([FromQuery]int page,[FromQuery]int pageSize,[FromQuery]string ?searchterm, CancellationToken cancellationToken)
        {
            var query = new GetSuppliersCommand(searchterm, page, pageSize);

            var result = await sender.Send(query, cancellationToken);

            return result.Match(x=>Ok(x),Problem);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetSupplier([FromRoute]Guid id, CancellationToken cancellationToken)
        {
            var query = new GetSupplierByIdQuery(id);

            var result = await sender.Send(query, cancellationToken);

            return result.Match(x=>Ok(x),Problem);
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteSupplier([FromRoute]Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteSupplierCommand(id);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(_=>NoContent(),Problem);
        }



    }
}
