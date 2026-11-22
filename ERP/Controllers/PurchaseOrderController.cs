using ERP.Application.Features.PurchaseOrder.Command.Create_PurchaseOrder;
using ERP.Application.Features.PurchaseOrder.Command.Update_Purchase_Order;
using ERP.Application.Features.PurchaseOrder.Command.Update_PurchaseOrder_Status;
using ERP.Application.Features.PurchaseOrder.Query.GetPurchaseOrderByID;
using ERP.Application.Features.PurchaseOrder.Query.GetPurchasesOrders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Api.Controllers
{

    [Route("purchaseOrders")]
    [Authorize]
    public class PurchaseOrderController(ISender sender):ApiController
    {
        [HttpPost]
        public async Task<IActionResult> CreatePurchaseOrder([FromBody]CreatePurchaseOrderCommand request,CancellationToken cancellationToken)
        {
          
            var command = new CreatePurchaseOrderCommand(request.SupplierId, request.ExpectedDelivery, request.Lines);

            var result=await sender.Send(command, cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }


        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdatePurchaseOrder([FromRoute]Guid id,[FromBody]UpdatePurchaseOrderCommand request,CancellationToken cancellationToken)
        {

            var command = new UpdatePurchaseOrderCommand(id, request.SupplierId, request.ExpectedDelivery, request.Lines);

            var result=await sender.Send(command, cancellationToken);

            return result.Match(_=>NoContent(), Problem);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPurchaseOrderById([FromRoute] Guid id,CancellationToken cancellationToken)
        {

            var command = new GetPurchaseOrderByIdQuery(id);

            var result=await sender.Send(command, cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }



        [HttpGet]
        public async Task<IActionResult> GetPurchaseOrders([FromQuery]int page, [FromQuery]int PageSize, [FromQuery]string? searchTerm, [FromQuery]string ?StatusFilter,CancellationToken cancellationToken)
        {

            var command = new GetPurchaseOrdersQuery(page,PageSize,searchTerm,StatusFilter);

            var result=await sender.Send(command, cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdatePurchaseStatus([FromRoute]Guid id,[FromQuery]string Status,CancellationToken cancellationToken)
        {

            var command = new UpdatePurchaseOrderStatusCommand(id, Status);

            var result=await sender.Send(command, cancellationToken);

            return result.Match(_ =>NoContent(), Problem);
        }



    }
}
