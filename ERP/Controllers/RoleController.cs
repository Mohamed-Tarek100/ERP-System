using ERP.Abstractions.Constants;
using ERP.Abstractions.Requests.RoleRequest;
using ERP.Application.Features.Role.Command.CreateRole;
using ERP.Application.Features.Role.Command.DeleteRole;
using ERP.Application.Features.Role.Command.UpdateRole;
using ERP.Application.Features.Role.Query.GetRoleById;
using ERP.Application.Features.Role.Query.GetRoles;
using ERP.Infrastructure.Identity.AuthorizationFilters;
using ERP.Infrastructure.Identity.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace ERP.Api.Controllers
{

    [Route("roles")]
    [Authorize]
    public class RoleController(ISender sender):ApiController
    {

        [HttpGet]
   
        public async Task<IActionResult> GetRoles(CancellationToken cancellationToken)
        {
            var result= await sender.Send(new GetRolesQuery(), cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }


        [HttpGet("{id}",Name ="GetRoleById")]
   
        public async Task<IActionResult> GetRoles([FromRoute]string id ,CancellationToken cancellationToken)
        {
            var result= await sender.Send(new GetRoleByIdQuery(id), cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }

        [HttpPost]
        [Authorize(Roles =DefaultRole.Admin)]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRquest request ,CancellationToken cancellationToken)
        {
            var command= new CreateRoleCommand(request.Name,request.Permissions);
            
            var result = await sender.Send(command, cancellationToken);


            return result.Match(x=>CreatedAtRoute(routeName: "GetRoleById", routeValues:new {id=result.Value.Id},value:x), Problem);
        }

        [HttpPut]
        [Authorize(Roles =DefaultRole.Admin)]
        public async Task<IActionResult> UpdateRole([FromBody] UpdateRoleRequest request ,CancellationToken cancellationToken)
        {
            var command = new UpdateRoleCommand(request.Id, request.Name, request.Permissions);
            
            var result = await sender.Send(command, cancellationToken);


            return result.Match(x=>Ok(x), Problem);
        }

        [HttpDelete("{id}")]
        [HasPermission(Permissions.DeleteUsers)]
        public async Task<IActionResult> UpdateRole([FromRoute] string id ,CancellationToken cancellationToken)
        {
            var command = new DeleteRoleCommand(id, cancellationToken);
            
            var result = await sender.Send(command, cancellationToken);


            return result.Match(_=> NoContent(), Problem);
        }

    }
}
