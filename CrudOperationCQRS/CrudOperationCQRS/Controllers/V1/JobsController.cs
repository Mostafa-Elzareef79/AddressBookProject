using CoreApplication.features.Auth.Commands.CmdLogin;
using CoreApplication.features.Job.Commands.CmdAddEditJob;
using CoreApplication.features.Job.Commands.CmdDeleteJob;
using CoreApplication.features.Job.Queries.GetByIdJobQuery;
using CoreApplication.features.Job.Queries.GetJobsQuery;
using Filter.Middlewares.JWT.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CrudOperationCQRS.Controllers.V1
{
    [Route("api/v1/[controller]")]
    [ApiController]
   [Authorize]
    public class JobsController : BaseApiController
    {

        [HttpPost("AddJob")]
        public async Task<IActionResult> AddJob([FromBody] CmdAddEdit_Job command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            command.Id = 0; 
            var result = await Mediator.Send(command);
            return Ok(result);
        }

      
        [HttpPut("EditJob")]
        public async Task<IActionResult> EditJob([FromBody] CmdAddEdit_Job command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            if (command.Id <= 0)
                return BadRequest("Invalid Job Id");

            var result = await Mediator.Send(command);
            return Ok(result);
        }

       
        [HttpDelete("DeleteJob")]
        public async Task<IActionResult> DeleteJob([FromBody] CmdDelete_Job command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("GetAllJobs")]
        public async Task<IActionResult> GetAllJobs()
        {
            var header = GlobalController.Get_Header(Request);
         var   userId = header.Item1;
            var result = await Mediator.Send(new GetAllJobsQuery { UserId = userId });
            return Ok(result);
        }

        [HttpGet("GetJobById")]
        public async Task<IActionResult> GetJobById([FromQuery] GetJobByIdQuery command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            var result = await Mediator.Send(command);
            return Ok(result);
        }
    }
}
