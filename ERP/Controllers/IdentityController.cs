using ERP.Application.Common.Interfaces;
using ERP.Application.Features.Identity.Command.ConfirmEmail;
using ERP.Application.Features.Identity.Command.ForgetPassword;
using ERP.Application.Features.Identity.Command.Register;
using ERP.Application.Features.Identity.Command.ResendConfirmationEmail;
using ERP.Application.Features.Identity.Command.ResetPassword;
using ERP.Application.Features.Identity.Query.GenerateToken;
using ERP.Application.Features.Identity.Query.GetUserInfo;
using ERP.Application.Features.Identity.Query.RefreshToken;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Api.Controllers
{
    [Route("identity")]
   
    public class IdentityController(ISender sender,IUser user) : ApiController
    {
        private readonly IUser _user = user;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]GenerateTokenQuery tokenQuery,CancellationToken cancellationToken)
        {
            var result= await sender.Send(tokenQuery,cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }

        [HttpPost("refreshtoken")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenQuery query,CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);

            return result.Match(x=>Ok(x), Problem);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody]RegisterCommand command,CancellationToken cancellationToken)
        {
            var result=await sender.Send(command,cancellationToken);
            return result.Match(x=>Ok(x),Problem);
        }
        [HttpPost("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromBody]ConfirmEmailCommand command,CancellationToken cancellationToken)
        {
            var result=await sender.Send(command,cancellationToken);
            return result.Match(x=>Ok(x),Problem);
        }
        [HttpPost("ResendConfirmationEmail")]
        public async Task<IActionResult> ResendConfirmationEmail([FromBody]ResendConfirmatiomEmailCommand command,CancellationToken cancellationToken)
        {
            var result=await sender.Send(command,cancellationToken);
            return result.Match(x=>Ok(x),Problem);
        }


        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordCommand command,CancellationToken cancellationToken)
        {
            
            var result= await sender.Send(command,cancellationToken);

            return result.Match(()=>Ok(),Problem);
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command,CancellationToken cancellationToken)
        {
            
            var result= await sender.Send(command,cancellationToken);

            return result.Match(()=>Ok(),Problem);
        }

        [HttpGet("GetUserInfo")]
        [Authorize]
        public async Task<IActionResult>GetUserInfo(CancellationToken cancellationToken)
        {
            var id = _user.Id;
            var result = await sender.Send(new GetUserInfoByIdQuery(id!), cancellationToken);

            return result.Match(x => Ok(x), Problem);
        }




    }
}
