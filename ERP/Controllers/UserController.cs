
using ERP.Abstractions.Requests;
using ERP.Application.Features.Users.Command.ChangePassword;
using ERP.Application.Features.Users.Command.CreateUser;
using ERP.Application.Features.Users.Command.SetupAccountForNewUser;
using ERP.Application.Features.Users.Command.UpdateUser;
using ERP.Application.Features.Users.Query.GetUserById;
using ERP.Application.Features.Users.Query.GetUsers;
using ERP.Infrastructure.Identity.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

namespace ERP.Api.Controllers
{
    [Route("users")]
    public class UserController(ISender sender):ApiController
    {

        [HttpGet]

        public async Task<IActionResult> GetUsers([FromQuery] int page, [FromQuery] int pageSize,CancellationToken cancellationToken)
        {
            var query = new GetUsersQuery(page, pageSize);
            var result = await sender.Send(query, cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }

        [HttpPost("ChangePassword")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody]ChangePasswordCommand request,CancellationToken cancellationToken)
        {
            var result= await sender.Send(request, cancellationToken);

            return result.Match(()=>Ok(), Problem);
        }

        [HttpGet("{id}")]
        [Authorize(Roles =DefaultRole.Admin)]

        public async Task<IActionResult> GetUser([FromRoute]string id,CancellationToken cancellationToken)
        {
            var result= await sender.Send(new GetUserByIdQuery(id), cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }

        [HttpPost("CreateUser")]
        [Authorize(Roles =DefaultRole.Admin)]

        public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command,CancellationToken cancellationToken)
        {
            
            var result= await sender.Send(command, cancellationToken);

            return result.Match(()=> Ok(), Problem);
        }

        [HttpPost("SetupAccountUser")]
        [Authorize(Roles =DefaultRole.Admin)]

        public async Task<IActionResult> setupaccount([FromBody] SetupAccountForNewUserCommand  command,CancellationToken cancellationToken)
        {
            
            var result= await sender.Send(command, cancellationToken);

            return result.Match(()=> Ok(), Problem);
        }

        [HttpPatch("UpdateUser/{id}")]
        [Authorize(Roles =DefaultRole.Admin)]

        public async Task<IActionResult> UpdateUser([FromRoute] string id, [FromBody]UpdateUserRequest request,CancellationToken cancellationToken)
        {
            var command = new UpdateUserCommand(id, request.FirstName, request.LastName, request.Roles);
            var result= await sender.Send(command, cancellationToken);

            return result.Match(_=>Ok(), Problem);
        }
        


    }
}
