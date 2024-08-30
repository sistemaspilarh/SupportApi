using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SupportApi.Models.DTO;
using SupportApi.Services.ServicesProcess.Users;

namespace SupportApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IServiceUsers serviceProcessUsers) : ControllerBase
    {
        private readonly IServiceUsers _serviceProcessUsers = serviceProcessUsers;

        [HttpPost("CreateUser")]
        [Authorize]
        public async Task<ActionResult<object>> CreateUser([FromBody] DtoUser request)
        {
            try
            {
                return await _serviceProcessUsers.CreateUser(request);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                var jsonError = JsonConvert.SerializeObject(errorResponse);
                return BadRequest(jsonError);
            }
        }
        [HttpGet("ValidateUser/{email}/{pass}")]
        public async Task<ActionResult<object>> ValidateUser(string email, string pass)
        {
            try
            {
                return await _serviceProcessUsers.ValidateUser(email, pass);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                var jsonError = JsonConvert.SerializeObject(errorResponse);
                return BadRequest(jsonError);
            }
        }
        [HttpGet("GetUserList")]
        [Authorize]
        public async Task<IActionResult> GetUserList([FromQuery] int? userId = null)
        {
            var users = await _serviceProcessUsers.GetUserList(userId);
            return Ok(users);
        }
        [HttpPut("UpdateUser")]
        [Authorize]
        public async Task<ActionResult<object>> UpdateUser([FromBody] DtoUser request)
        {
            try
            {
                return await _serviceProcessUsers.UpdateUser(request);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                var jsonError = JsonConvert.SerializeObject(errorResponse);
                return BadRequest(jsonError);
            }
        }
        [HttpPut("ResetUserPass")]
        [Authorize]
        public async Task<ActionResult<object>> ResetUserPass([FromBody] DtoResetPass request)
        {
            try
            {
                return await _serviceProcessUsers.ResetUserPass(request);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                var jsonError = JsonConvert.SerializeObject(errorResponse);
                return BadRequest(jsonError);
            }
        }
        [HttpPost("AddRoles")]
        [Authorize]
        public async Task<ActionResult<object>> AddRoles([FromBody] DtoRoles request)
        {
            try
            {
                return await _serviceProcessUsers.AddRoles(request);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                var jsonError = JsonConvert.SerializeObject(errorResponse);
                return BadRequest(jsonError);
            }
        }
        [HttpPut("UpdateUserRoles")]
        [Authorize]
        public async Task<ActionResult<object>> UpdateUserRoles([FromBody] DtoUserRoles request)
        {
            try
            {
                return await _serviceProcessUsers.UpdateUserRoles(request);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                var jsonError = JsonConvert.SerializeObject(errorResponse);
                return BadRequest(jsonError);
            }
        }
        [HttpPost("AddUserRoles")]
        [Authorize]
        public async Task<ActionResult<object>> AddUserRoles([FromBody] DtoUserRoles request)
        {
            try
            {
                return await _serviceProcessUsers.AddUserRoles(request);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                var jsonError = JsonConvert.SerializeObject(errorResponse);
                return BadRequest(jsonError);
            }
        }
        [HttpPost("ValidateToken/{token}")]
        public async Task<ActionResult<object>> ValidateToken(string token)
        {
            try
            {
                return await _serviceProcessUsers.ValidateToken(token);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                var jsonError = JsonConvert.SerializeObject(errorResponse);
                return BadRequest(jsonError);
            }
        }
        [HttpGet("GetRoles")]
        [Authorize]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _serviceProcessUsers.GetRoles();
            return Ok(roles);
        }
    }
}
