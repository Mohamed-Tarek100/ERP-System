using ERP.Application.Features.Category.Command.Create_Category;
using ERP.Application.Features.Category.Query.Get_Categories;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Api.Controllers
{
    [Route("Categories")]
    [Authorize]
    public class CategoryController(ISender sender):ApiController
    {

        [HttpPost("new")]

        public async Task<IActionResult>CreateCategory([FromBody]string name,CancellationToken cancellationToken)
        {
            var command = new CreateCategoryCommand(name);
            var result = await sender.Send(command, cancellationToken);

            return result.Match(x=>Ok(x),Problem);
        }


        [HttpGet]

        public async Task<IActionResult> GetCategories([FromQuery]int page, [FromQuery]int pageSize, [FromQuery]string? searchItem,CancellationToken cancellationToken)
        {
            var qury = new GetCategoriesQuery(page, pageSize, searchItem);
            var result = await sender.Send(qury, cancellationToken);

            return result.Match(x=>Ok(x),Problem);
        }

    }
}
