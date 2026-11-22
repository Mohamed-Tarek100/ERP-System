using ERP.Abstractions.Requests.ProductRequest;
using ERP.Application.Features.Customer.Query.GetCustomerById;
using ERP.Application.Features.Product.Command.Adjust_Stock;
using ERP.Application.Features.Product.Command.CreateProduct;
using ERP.Application.Features.Product.Command.Delete_Product;
using ERP.Application.Features.Product.Command.Update_Product;
using ERP.Application.Features.Product.Query.Get_Product_ByID;
using ERP.Application.Features.Product.Query.Get_Products;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Api.Controllers
{
    [Route("products")]
    [Authorize]
    public class ProductController(ISender sender):ApiController
    {

        [HttpPost("new")]
        public async Task<IActionResult> CreateProduct([FromBody]CreateProductcommand request,CancellationToken cancellationToken)
        {
            var result = await sender.Send(request, cancellationToken);
            return result.Match(x => Ok(x), Problem);
        }


        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery]int page, [FromQuery]int pageSize,[FromQuery]string? searchTerm, [FromQuery] Guid? category,[FromQuery] bool lowStock = false,
    CancellationToken cancellationToken = default)
        {

            var query = new GetProductsQuery(page, pageSize, searchTerm, category, lowStock);

            var result = await sender.Send(query, cancellationToken);
            return result.Match(x => Ok(x), Problem);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProducts([FromRoute]Guid id,    CancellationToken cancellationToken = default)
        {

            var query = new GetProductByIdQuery(id);

            var result = await sender.Send(query, cancellationToken);
            return result.Match(x => Ok(x), Problem);
        }

        [HttpPut("{id:guid}/edit")]
        public async Task<IActionResult> UpdateProducts([FromBody]UpdateProductRequest request, [FromRoute]Guid id,    CancellationToken cancellationToken = default)
        {

            var command = new UpdateProductCommand(
       id,
       request.Name,
       request.Sku,
       request.CategoryId,
       request.UnitPrice,
       request.CostPrice,
       request.ReorderLevel);

            var result = await sender.Send(command, cancellationToken);
            return result.Match(x => Ok(x), Problem);
        }


        [HttpPatch("{id:guid}/stock")]
        public async Task<IActionResult> AdjustStock([FromBody]AdjustStockCommand request, [FromRoute]Guid id,CancellationToken cancellationToken = default)
        {

            var command = new AdjustStockCommand(id, request.QuantityCahnge, request.reoson);
            var result = await sender.Send(command, cancellationToken);
            return result.Match(_=>NoContent(), Problem);
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteProduct([FromRoute]Guid id,CancellationToken cancellationToken = default)
        {

            var command = new DeleteProductCommand(id);
            var result = await sender.Send(command, cancellationToken);
            return result.Match(_=>NoContent(), Problem);
        }




    }
}
