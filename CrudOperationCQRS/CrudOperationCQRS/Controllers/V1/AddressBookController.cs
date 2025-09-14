using CoreApplication.features.AddressBook.Commands.AddEditAddressBook;
using CoreApplication.features.AddressBook.Commands.DeleteAddressBook;
using CoreApplication.features.AddressBook.Queries.AddressBookByIdQuery;
using CoreApplication.features.AddressBook.Queries.GetAddressBookQuery;
using CoreApplication.features.AddressBook.Queries.GetExcelData;
using CoreApplication.features.Auth.Commands.CmdLogin;
using Filter.Middlewares.JWT.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CrudOperationCQRS.Controllers.V1
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class AddressBookController : BaseApiController
    {

        [HttpPost("AddAddressBook")]
        public async Task<IActionResult> AddAddressBook([FromBody] CmdAddEditAddressBook command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            command.Id = 0; 
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("EditAddressBook")]
        public async Task<IActionResult> EditAddressBook([FromBody] CmdAddEditAddressBook command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            if (command.Id <= 0)
                return BadRequest("Invalid AddressBook Id");

            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("DeleteAddressBook")]
        public async Task<IActionResult> DeleteAddressBook([FromBody] CmdDeleteAddressBook command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("SearchAddressBooks")]
        public async Task<IActionResult> SearchAddressBooks([FromQuery] GetAddressBooks query)
        {
            var header = GlobalController.Get_Header(Request);
            query.UserId = header.Item1;
            var result = await Mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("GetAddressBookById")]
        public async Task<IActionResult> GetAddressBookById( [FromQuery] GetAddressBookByIdQuery command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            var result = await Mediator.Send(command);
            return Ok(result);
        }
        [HttpGet("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromQuery] GetExcelDataQuery command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;

            var response = await Mediator.Send(command);
            return Ok(response);
        }

    }
}
