using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Tickets
{
    public interface IServiceTickets
    {
        Task<ActionResult<object>> CreateTicket(DtoTicket request);
        Task<ActionResult<object>> ProcessTicket(ProcessTicket request);
        Task<ActionResult<object>> ReasignTicket(int idTicket, int idNewUser, string user);
        Task<ActionResult<object>> CreateManualTicket(DtoManualTicket request);
        Task<IEnumerable<dynamic>> GetTicketsList(int userId);
        Task<IEnumerable<dynamic>> GetTickestListAll();
        Task<IEnumerable<dynamic>> GetUserListAdmin();
        Task<IEnumerable<dynamic>> GetTicketHistory(int idTicket);
        Task<TicketAttachments> GetFileById(int id);
        Task<TicketAttachments> GetFileMsgById(int id);
    }
}
