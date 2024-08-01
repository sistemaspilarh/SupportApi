using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportApi.Models;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Tickets
{
    public class ServiceTickets(SupportPilarhContext context) : IServiceTickets
    {
        private readonly SupportPilarhContext _context = context;

        public async Task<ActionResult<object>> CreateTicket(DtoTicket request)
        {
            object jsonReturn;
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var ticket = new Ticket
                {
                    CreatedUser = request.CreatedUser,
                    CategoryId = request.CategoryID,
                    Description = request.Description.Trim().ToUpper(),
                    StatusId = request.StatusId,
                    CreatedAt = DateTime.Now,
                };

                _context.Tickets.Add(ticket);
                await _context.SaveChangesAsync();

                //Agregar adjuntos
                foreach (var file in request.Attachments)
                {
                    var ticketAttachment = new TicketAttachment
                    {
                        TicketId = ticket.Id,
                        FileName = file.FileName,
                        ContentType = file.ContentType,
                        FileData = file.FileData,
                        CreatedAt = DateTime.Now
                    };
                    _context.TicketAttachments.Add(ticketAttachment);
                }

                await _context.SaveChangesAsync();

                //guardar en la tabla del historial del ticket
                var ticketHistory = new TicketStatusHistory
                {
                    TicketId = ticket.Id,
                    NewStatusId = request.StatusId,
                    ProcessedAt = DateTime.Now,
                    ProcessedBy = request.CreatedUser
                };
                _context.TicketStatusHistories.Add(ticketHistory);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                jsonReturn = new { message = "Se registró con éxito", code = 200 };
                return jsonReturn;
            }
            catch (Exception ex)
            {
                jsonReturn = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return jsonReturn;
            }
        }
        public async Task<ActionResult<object>> ProcessTicket(ProcessTicket request)
        {
            object jsonReturn;

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var ticket = await _context.Tickets.Include(s => s.Status).FirstOrDefaultAsync(t => t.Id == request.TicketId);

                if (ticket == null)
                {
                    jsonReturn = new
                    {
                        message = "Ticket no encontrado.",
                        code = 400
                    };
                    return jsonReturn;
                }
                //Estado anterior
                int? previousStatudId = ticket.StatusId;

                //Actualizar al nuevo estado
                ticket.StatusId = request.StatusId;
                ticket.UpdatedAt = DateTime.Now;
                _context.Tickets.Update(ticket);

                //Registrar el cambio en la tabla del historial del ticket
                var statusHistory = new TicketStatusHistory
                {
                    TicketId = request.TicketId,
                    Coment = request.Coment.Trim().ToUpper(),
                    PreviousStatusId = previousStatudId,
                    NewStatusId = request.StatusId,
                    ProcessedAt = DateTime.Now,
                    ProcessedBy = request.ProcessedBy
                };
                _context.TicketStatusHistories.Add(statusHistory);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                jsonReturn = new { message = "Se registró con éxito", code = 200 };
                return jsonReturn;
            }
            catch (Exception ex)
            {
                jsonReturn = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return jsonReturn;
            }

        }
    }
}
