using Microsoft.AspNetCore.Authorization;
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
        [HttpPost("ReasignTicket/{idTicket}/{idNewUser}/{user}")]
        public async Task<ActionResult<object>> ReasignTicket(int idTicket, int idNewUser, string user)
        {
            try
            {
                return await _serviceTicket.ReasignTicket(idTicket, idNewUser, user);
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
        [HttpPost("CreateManualTicket")]
        public async Task<ActionResult<object>> CreateManualTicket([FromBody] DtoManualTicket request)
        {
            try
            {
                return await _serviceTicket.CreateManualTicket(request);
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
        [HttpGet("GetTicketsList/{userId}")]
        public async Task<IActionResult> GetTicketsList(int userId)
        {
            try
            {
                var tickets = await _serviceTicket.GetTicketsList(userId);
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
        [HttpGet("GetTickestListAll")]
        public async Task<IActionResult> GetTickestListAll()
        {
            try
            {
                var tickets = await _serviceTicket.GetTickestListAll();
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
        [HttpGet("GetUserListAdmin")]
        public async Task<IActionResult> GetUserListAdmin()
        {
            try
            {
                var tickets = await _serviceTicket.GetUserListAdmin();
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
        [HttpGet("GetTicketHistory/{idTicket}")]
        public async Task<IActionResult> GetTicketHistory(int idTicket)
        {
            try
            {
                var ticketsH = await _serviceTicket.GetTicketHistory(idTicket);
                return Ok(ticketsH);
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

        [HttpGet("DownloadFile/{id}")]
        public async Task<IActionResult> DownloadFile(int id)
        {
            var fileDto = await _serviceTicket.GetFileById(id);
            if (fileDto == null)
            {
                return NotFound();
            }

            return File(fileDto.FileData, fileDto.ContentType, fileDto.FileName);
        }
        [HttpGet("DownloadFileMsg/{id}")]
        public async Task<IActionResult> DownloadFileMsg(int id)
        {
            var fileDto = await _serviceTicket.GetFileMsgById(id);
            if (fileDto == null)
            {
                return NotFound();
            }

            return File(fileDto.FileData, fileDto.ContentType, fileDto.FileName);
        }
    }
}
