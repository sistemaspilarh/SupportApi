using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SupportApi.Models.DTO;
using SupportApi.Services.ServicesProcess.Functions;

namespace SupportApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FunctionController(IServiceFunctions serviceFunctions) : ControllerBase
    {
        private readonly IServiceFunctions _serviceFunctions = serviceFunctions;

        [HttpPost("CreateFunction")]
        public async Task<ActionResult<object>> CreateFunction([FromBody] DtoFunction request)
        {
            try
            {
                return await _serviceFunctions.CreateFunction(request);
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
        [HttpPut("UpdateFunction")]
        public async Task<ActionResult<object>> UpdateFunction([FromBody] DtoFunction request)
        {
            try
            {
                return await _serviceFunctions.UpdateFunction(request);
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
        [HttpGet("GetFunctionList")]
        public async Task<IActionResult> GetFunctionList()
        {
            var users = await _serviceFunctions.GetFunctionList();
            return Ok(users);
        }
        [HttpPost("CreateFunctionCategory")]
        public async Task<ActionResult<object>> CreateFunctionCategory([FromBody] DtoFunctionCategory request)
        {
            try
            {
                return await _serviceFunctions.CreateFunctionCategory(request);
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
        [HttpPut("UpdateFunctionCategory")]
        public async Task<ActionResult<object>> UpdateFunctionCategory([FromBody] DtoFunctionCategory request)
        {
            try
            {
                return await _serviceFunctions.UpdateFunctionCategory(request);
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
        [HttpGet("GetFunctionCategory")]
        public async Task<IActionResult> GetFunctionCategory([FromQuery] int id)
        {
            var users = await _serviceFunctions.GetFunctionCategory(id);
            return Ok(users);
        }
        [HttpPost("CreateUserFunction")]
        public async Task<ActionResult<object>> CreateUserFunction([FromBody] DtoUserFunction request)
        {
            try
            {
                return await _serviceFunctions.CreateUserFunction(request);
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
        [HttpPut("UpdateUserFunction")]
        public async Task<ActionResult<object>> UpdateUserFunction([FromBody] DtoUserFunction request)
        {
            try
            {
                return await _serviceFunctions.UpdateUserFunction(request);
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
        [HttpGet("GetUserFunctions")]
        public async Task<IActionResult> GetUserFunctions([FromQuery] int id)
        {
            var users = await _serviceFunctions.GetUserFunctions(id);
            return Ok(users);
        }
    }
}
