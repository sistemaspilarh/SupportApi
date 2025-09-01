using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Tickets
{
    public interface IServiceTickets
    {
        Task<ActionResult<object>> CreateTicket(DtoTicket request);
        Task<ActionResult<object>> ProcessTicket(ProcessTicket request);
        Task<ActionResult<object>> CloseTicket(ProcessTicket request);
        Task<ActionResult<object>> CloseDueTickets(string masterKeyH, int statusId);
        Task<ActionResult<object>> ReasignTicket(int idTicket, int idNewUser, string user);
        Task<ActionResult<object>> CreateManualTicket(DtoManualTicket request);
        Task<IEnumerable<dynamic>> GetTicketsList(int userId);
        Task<IEnumerable<dynamic>> GetTickestListAll();
        Task<IEnumerable<object>> GetTicketListFilter(string? filter);
        Task<IEnumerable<dynamic>> GetUserListAdmin(int idCat);
        Task<IEnumerable<dynamic>> GetTicketHistory(int idTicket);
        Task<TicketAttachments> GetFileById(int id);
        Task<TicketAttachments> GetFileMsgById(int id);
    }
}
