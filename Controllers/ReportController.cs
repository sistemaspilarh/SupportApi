using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SupportApi.Services.ServicesProcess.Reports;

namespace SupportApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportController(IServiceReports serviceReports) : ControllerBase
    {
        private readonly IServiceReports _serviceReports = serviceReports;

        [HttpGet("GetTicketsByState")]
        public async Task<IActionResult> GetTicketsByState()
        {
            try
            {
                var tickets = await _serviceReports.GetTicketsByState();
                return Ok(tickets);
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
        [HttpGet("GetTicketTimeResolution")]
        public async Task<IActionResult> GetTicketTimeResolution()
        {
            try
            {
                var tickets = await _serviceReports.GetTicketTimeResolution();
                return Ok(tickets);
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
        [HttpGet("GetTRDetails/{param}")]
        public async Task<IActionResult> GetTRDetails(string param)
        {
            try
            {
                var tickets = await _serviceReports.GetTRDetails(param);
                return Ok(tickets);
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
        [HttpGet("GetTicketCatByUser/{userId}")]
        public async Task<IActionResult> GetTicketCatByUser(int userId)
        {
            try
            {
                var tickets = await _serviceReports.GetTicketCatByUser(userId);
                return Ok(tickets);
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
    }
}
