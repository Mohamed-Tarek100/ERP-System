using ERP.Api.Contracts.Project;
using ERP.Application.Features.Product.Command.CreateProduct;
using ERP.Application.Features.Project.Command.CreateProject;
using ERP.Application.Features.Project.Dtos;
using ERP.Infrastructure.Identity.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Api.Controllers
{
    [Route("project")]
    [Authorize]
    public class ProjectController(ISender sender):ApiController
    {

        [HttpPost]
        [Authorize(Roles =DefaultRole.Admin)]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProjectCommand request, CancellationToken cancellationToken)
        {
            var command = new CreateProjectCommand(request.Name, request.Description, request.OwnerId, request.StartDate, request.DueDate, request.Status);

            var result = await sender.Send(command, cancellationToken);
            return result.Match(x => Ok(x), Problem);
        }
    }
}
