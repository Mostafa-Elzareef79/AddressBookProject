using CoreApplication.Enums;
using CoreApplication.features.Auth.Commands.CmdLogin;
using CoreApplication.features.Auth.Commands.CmdRefreshToken;
using CoreApplication.features.Auth.Commands.CmdRegister;
using CoreApplication.features.Auth.Commands.Logout;
using CoreApplication.Models;
using CoreApplication.wrapers;
using Filter.Middlewares.JWT.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using resourses;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CrudOperationCQRS.Controllers.V1
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : BaseApiController
    {

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] CmdRegister command)
        {
            var result = await Mediator.Send(command);
            if (result.Succeeded)
                return Ok(result);

            else
            {
                return BadRequest(result);
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] CmdLogin command)
        {
            var result = await Mediator.Send(command);

            if (result.Succeeded)
            {
                
                return Ok(result);
            }

            return Unauthorized(result);
        }


        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] CmdRefreshToken_Access command)
        {
            var header = GlobalController.Get_Header(Request);
            command.UserId = header.Item1;
            var result = await Mediator.Send(command);

            if (result.Succeeded)
            {

                return Ok(result);
            }

            return Unauthorized(result);
        }


        [Filter.Middlewares.JWT.Filters.Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var header = GlobalController.Get_Header(Request);
            var UserId = header.Item1;

            var command = new CmdLogout { UserId = UserId };
            var response = await Mediator.Send(command);

            if (!response.Succeeded)
                return BadRequest(response);

            return Ok(response);
        }

    }
}
