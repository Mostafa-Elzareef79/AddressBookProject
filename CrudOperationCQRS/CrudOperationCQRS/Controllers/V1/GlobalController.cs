using CoreApplication.features.AddressBook.Commands.AddEditAddressBook;
using CoreApplication.features.Global.Queries.GetDDl;
using Filter.Middlewares.JWT.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace CrudOperationCQRS.Controllers.V1
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class GlobalController : BaseApiController
    {
        private IHostingEnvironment _env;
        public GlobalController(IHostingEnvironment env)
        {
            _env = env;


        }
        public static Tuple<string> Get_Header(HttpRequest Request)
        {
            var header_user = Request.Headers.FirstOrDefault(h => h.Key.Equals("x-user-id"));
            
            string user_id = ((header_user.Value.Count > 0 && header_user.Value.ToString() != null && header_user.Value.First().ToString().Trim() != "") ? (header_user.Value.First().Trim()) : (""));


            return new Tuple<string>( user_id);
        }
        [HttpGet("GetDDl")]
        public async Task<IActionResult> GetDDl([FromQuery] GetDDLByKeyQuery command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;

            var result = await Mediator.Send(command);
            return Ok(result);
        }
    }
}
