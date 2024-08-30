using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SupportApi.Models.DTO;
using SupportApi.Services.EmailService;
using SupportApi.Services.ServicesProcess.Tickets;
using SupportApi.Services.SmsService;

namespace SupportApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketController(IServiceTickets serviceTickets, IEmailService emailService, ISmsService smsService) : ControllerBase
    {
        private readonly IServiceTickets _serviceTicket = serviceTickets;
        private readonly IEmailService _emailService = emailService;
        private readonly ISmsService _smsService = smsService;

        [HttpPost("CreateTicket")]
        public async Task<ActionResult<object>> CreateTicket([FromBody] DtoTicket request)
        {
            try
            {
                return await _serviceTicket.CreateTicket(request);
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

        [HttpPost("ProcessTicket")]
        public async Task<ActionResult<object>> ProcessTicket([FromBody] ProcessTicket request)
        {
            try
            {
                return await _serviceTicket.ProcessTicket(request);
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
        [HttpPost("SendEmail")]
        public async Task<ActionResult<object>> SendEmail([FromBody] DtoEmail request)
        {
            try
            {
                 return await _emailService.SendEmail(request);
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
        [HttpPost("SendMessage")]
        public async Task<ActionResult<object>> SendMessage(DtoSms request)
        {
            try
            {
                return await _smsService.SendMessage(request);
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
