using CoreApplication.Enums;
using CoreApplication.features.Auth.Commands.CmdLogin;
using CoreApplication.features.Department.Commands.CmdAddEditDepartment;
using CoreApplication.features.Department.Commands.CmdDeleteDepartment;
using CoreApplication.features.Department.Queries.GetDepartmentByIdQuery;
using CoreApplication.features.Department.Queries.GetDepartmentQuery;
using Filter.Middlewares.JWT.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using resourses;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CrudOperationCQRS.Controllers.V1
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmentController : BaseApiController
    {
        [HttpPost("AddDepartment")]
        public async Task<IActionResult> AddDepartment([FromBody] CmdAddEdit_Department command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            command.Id = 0; 
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("EditDepartment")]
        public async Task<IActionResult> EditDepartment([FromBody] CmdAddEdit_Department command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            if (command.Id <= 0)
                return BadRequest("Invalid Department Id");

            var result = await Mediator.Send(command);
            return Ok(result);
        }


        [HttpDelete("DeleteDepartment")]
        public async Task<IActionResult> DeleteDepartment ( [FromBody]CmdDelete_Department command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            var result = await Mediator.Send(command);
            return Ok(result);
        }
        [HttpGet("GetAllDepartments")]
        public async Task<IActionResult> GetAllDepartments()
        {
            var header = GlobalController.Get_Header(Request);
            var userId= header.Item1;
  
            var result = await Mediator.Send(new GetAllDepartmentsQuery { UserId = userId });
            return Ok(result);
        }
        [HttpGet("GetDepartmentById")]
        public async Task<IActionResult> GetDepartmentById([FromQuery] GetDepartmentById_Query command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            var result = await Mediator.Send(command);
            return Ok(result);
        }

    }
}
