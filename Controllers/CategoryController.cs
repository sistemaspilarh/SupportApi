using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SupportApi.Models.DTO;
using SupportApi.Services.ServicesProcess.Categories;

namespace SupportApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController(IServiceCategory serviceCategory) : ControllerBase
    {
        private readonly IServiceCategory _serviceCategory = serviceCategory;

        [HttpPost("CreateCategory")]
        public async Task<ActionResult<object>> CreateCategory([FromBody] DtoCategory request)
        {
            try
            {
                return await _serviceCategory.CreateCategory(request);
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
        [HttpPut("UpdateCategory")]
        public async Task<ActionResult<object>> UpdateCategory([FromBody] DtoCategory request)
        {
            try
            {
                return await _serviceCategory.UpdateCategory(request);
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
        [HttpGet("GetCategoryList")]
        public async Task<IActionResult> GetCategoryList()
        {
            var categories = await _serviceCategory.GetCategoryList();
            return Ok(categories);
        }
        [HttpGet("GetPriorityLevel")]
        public async Task<IActionResult> GetPriorityLevel()
        {
            var priorityLevel = await _serviceCategory.GetPriorityLevel();
            return Ok(priorityLevel);   
        }

    }
}
