using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SupportApi.Models.DTO;
using SupportApi.Services.ServicesProcess.Branches;

namespace SupportApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BranchController(IServiceBranch serviceBranch) : ControllerBase
    {
        private readonly IServiceBranch _serviceBranch = serviceBranch;

        [HttpPost("CreateBranch")]
        public async Task<ActionResult<object>> CreateBranch([FromBody] DtoBranch request)
        {
            try
            {
                return await _serviceBranch.CreateBranch(request);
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
        [HttpPut("UpdateBranch")]
        public async Task<ActionResult<object>> UpdateBranch([FromBody] DtoBranch request)
        {
            try
            {
                return await _serviceBranch.UpdateBranch(request);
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
        [HttpGet("GetBranchList")]
        public async Task<ActionResult> GetBranchList([FromQuery] int? branchId = null)
        {
            var branches = await _serviceBranch.GetBranchList(branchId);
            return Ok(branches);
        }
    }
}
