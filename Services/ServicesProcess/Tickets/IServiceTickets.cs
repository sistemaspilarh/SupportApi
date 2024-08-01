using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Tickets
{
    public interface IServiceTickets
    {
        Task<ActionResult<object>> CreateTicket(DtoTicket request);
        Task<ActionResult<object>> ProcessTicket(ProcessTicket request);
    }
}
