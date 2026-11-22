using ERP.Application.Features.Department.Query.GetDepartments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Api.Controllers
{

    [Route("departments")]
    [Authorize]
    public class DepartmentController(ISender sender):ApiController
    {

        [HttpGet]
        public async Task<IActionResult>GetDepartments( [FromQuery]int Page,[FromQuery]int PageSize, CancellationToken cancellationToken)
        {

            var query = new GetDepartmentsQuery(Page, PageSize);

            var result = await sender.Send(query, cancellationToken);

            return result.Match(x => Ok(x), Problem);

        }



    }
}
