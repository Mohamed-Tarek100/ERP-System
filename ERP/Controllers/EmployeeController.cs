
using ERP.Abstractions.Requests.EmployeeRequest;
using ERP.Application.Features.Employee.Command.CreateEmployee;
using ERP.Application.Features.Employee.Command.DeleteEmployee;
using ERP.Application.Features.Employee.Command.UpdateEmployee;
using ERP.Application.Features.Employee.Query.GetEmployeeByID;
using ERP.Application.Features.Employee.Query.GetEmployees;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Api.Controllers
{

    [Route("employees")]
    [Authorize]
    public class EmployeeController(ISender sender):ApiController
    {
        [HttpPost("new")]
        public async Task<IActionResult>CreateEmployee([FromBody]CreateEmployeeRequest request,CancellationToken cancellationToken)
        {
            var command = new CreateEmployeeCommand(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Phone,
                request.Position,
                request.Salary,
                request.HireDate,
                request.DepartmentId);

            var result =await  sender.Send(command, cancellationToken);

            return result.Match(x => Ok(x), Problem);


        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute]Guid id,CancellationToken cancellationToken)
        {
            var query = new GetEmployeeByIdQuery(id);

            var result =await  sender.Send(query, cancellationToken);

            return result.Match(x => Ok(x), Problem);


        }


        [HttpGet()]
        public async Task<IActionResult> GetEmployees([FromQuery]int page,[FromQuery]int pageSize, CancellationToken cancellationToken)

        {
            var query = new GetEmployeesQuery(page,pageSize); 

            var result =await  sender.Send(query, cancellationToken);

            return result.Match(x => Ok(x), Problem);


        }

        [HttpPatch("{id:guid}")]

        public async Task<IActionResult> UpdateEmployee([FromRoute]Guid id, [FromBody]UpdateEmployeeRequest request,CancellationToken cancellationToken)
        {
            
            
            var command = new UpdateEmployeeCommand(id, request.FirstName, request.LastName, request.Email, request.Phone, request.Position, request.Salary, request.HireDate, request.DepartmentId); ;

            var result = await sender.Send(command,cancellationToken);


            return result.Match(x => Ok(x), Problem);

        }

        [HttpDelete("{id:guid}")]

        public async Task<IActionResult> DeleteEmployee([FromRoute] Guid id,CancellationToken cancellationToken)
        {
            var result = await sender.Send(new DeleteEmployeeCommand(id), cancellationToken);

            return result.Match(_ => NoContent(), Problem);
        }




    }
}
