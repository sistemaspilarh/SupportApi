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
        [HttpGet("ValidateUser/{email}/{pass}/{pushToken}")]
        public async Task<ActionResult<object>> ValidateUser(string email, string pass, string pushToken)
        {
            try
            {
                return await _serviceProcessUsers.ValidateUser(email, pass, pushToken);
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
        //[HttpPost("ValidateUserAsync/{email}/{pass}")]
        //public async Task<IActionResult> ValidateUserAsync(string email, string pass)
        //{
        //    try
        //    {
        //        var result = await _serviceProcessUsers.ValidateUserAsync(email, pass, HttpContext);
        //        if (((dynamic)result).code == 200)
        //        {
        //            return Ok(result);
        //        }
        //        else
        //        {
        //            return BadRequest(result);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        var errorResponse = new
        //        {
        //            message = "Error: " + ex.Message,
        //            code = 400
        //        };
        //        var jsonError = JsonConvert.SerializeObject(errorResponse);
        //        return BadRequest(jsonError);
        //    }
        //}
        [HttpPost("CerrarSesion")]
        [Authorize]
        public IActionResult CerrarSesion()
        {
            Response.Cookies.Delete("AuthToken");
            return Ok(new { message = "Sesión cerrada correctamente" });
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
        [HttpGet("GetFromToken/{token}")]
        [Authorize]
        public async Task<ActionResult<object>> GetFromToken(string token)
        {
            try
            {
                return await _serviceProcessUsers.GetFromToken(token);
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
        [HttpPost("GenerateOTP/{email}")]
        public async Task<ActionResult<object>> GenerateOTP(string email)
        {
            try
            {
                return await _serviceProcessUsers.GenerateOTP(email);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400,
                    IsValid = false
                };
                var jsonError = JsonConvert.SerializeObject(errorResponse);
                return BadRequest(jsonError);
            }
        }
        [HttpPost("ValidateOTP/{email}/{secureOTP}")]
        public async Task<ActionResult<object>> ValidateOTP(string email, string secureOTP)
        {
            try
            {
                return await _serviceProcessUsers.ValidateOTP(email, secureOTP);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400,
                    IsValid = false
                };
                var jsonError = JsonConvert.SerializeObject(errorResponse);
                return BadRequest(jsonError);
            }
        }


    }
}
