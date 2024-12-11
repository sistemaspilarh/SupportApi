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
        [HttpPost("CreateCategoryRole")]
        public async Task<ActionResult<object>> CreateCategoryRole([FromBody] DtoCategoryRole request)
        {
            try
            {
                return await _serviceCategory.CreateCategoryRole(request);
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
        [HttpPost("DeleteRoleCategoryById/{id}")]
        public async Task<bool> DeleteRoleCategoryById(int id)
        {
            try
            {
                return await _serviceCategory.DeleteRoleCategoryById(id);
            }
            catch (Exception)
            {
                return false;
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
        [HttpGet("GetCategoryListByUserId/{userId}")]
        public async Task<IActionResult> GetCategoryListByUserId(int userId)
        {
            var categories = await _serviceCategory.GetCategoryListByUserId(userId);
            return Ok(categories);
        }

        [HttpGet("GetCategoryRoleList")]
        public async Task<IActionResult> GetCategoryRoleList()
        {
            var catRoleList = await _serviceCategory.GetCategoryRoleList();
            return Ok(catRoleList);
        }

        [HttpGet("GetPriorityLevel")]
        public async Task<IActionResult> GetPriorityLevel()
        {
            var priorityLevel = await _serviceCategory.GetPriorityLevel();
            return Ok(priorityLevel);
        }

    }
}
