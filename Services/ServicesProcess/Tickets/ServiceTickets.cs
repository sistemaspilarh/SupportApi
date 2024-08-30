using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using SupportApi.Models;
using SupportApi.Models.DTO;
using SupportApi.Services.EmailService;
using SupportApi.Services.SmsService;

namespace SupportApi.Services.ServicesProcess.Tickets
{
    public class ServiceTickets(SupportPilarhContext context, IEmailService emailService, ISmsService smsService) : IServiceTickets
    {
        private readonly SupportPilarhContext _context = context;
        private readonly IEmailService _emailService = emailService;
        private readonly ISmsService _smsService = smsService;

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
                    ProcessedBy = request.ProcessedBy
                };
                _context.TicketStatusHistories.Add(ticketHistory);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                //find users assigned to the functions category
                var users = from fc in _context.FunctionCategories
                            join uf in _context.UserFunctions on fc.FunctionId equals uf.FunctionId
                            join u in _context.Users on uf.UserId equals u.Id
                            where fc.CategoryId == request.CategoryID & uf.State == true & fc.State == true & u.State == true
                            select new
                            {
                                u.Email,
                                u.FirstName,
                                u.CellPhone,
                                subCat = fc.Category.CategoryName,
                                Cat = fc.Category.Parent.CategoryName,
                                funcionChild = fc.Function.FunctionName,
                                function = fc.Function.Parent.FunctionName,
                                priority = fc.Category.Priority.PriorityName,
                                cellPhone = u.CellPhone,
                            };
                string firmaHtml = $@"
<table style='font-family: Segoe UI, Arial, sans-serif; font-size: 14px; color: #000000; border-radius: 20px; background-color: #f0f0f0; padding: 5px;'>
    <tr>
        <td style='padding: 5px;'>
            <p style='font-weight: bold; margin: 0;'>INFORMÁTICA</p>
            <p style='margin: 0;'>PILARH OPDF</p> 
            <p style='margin: 0;'>Correo Electrónico: <a href='mailto:sistemas@pilarh-opdf.org' style='color: #1a0dab;'>sistemas@pilarh-opdf.org</a></p> 
            <p style='margin: 0;'>Teléfono: +504-9971-4071</p>
        </td>
    </tr>
</table>";
                string mensajeConfidencialidad = @"
<p style='font-family: Segoe UI, Arial, sans-serif; font-size: 12px; color: #555555;'>
    Este mensaje y sus archivos adjuntos pueden contener información confidencial de PILARH OPDF. 
    Si usted no es el destinatario previsto, por favor notifíquenos de inmediato y elimine este mensaje. 
    Cualquier uso no autorizado de su contenido está prohibido.
</p>
<p style='font-family: Segoe UI, Arial, sans-serif; font-size: 12px; color: #555555;'>
    Nota: El enlace para restablecer su contraseña es válido por 2 horas.
</p>";
                var user = users.FirstOrDefault();
                var userFrom = _context.Users.Where(u => u.Id == request.CreatedUser).Include(u => u.Branch).FirstOrDefault();
                string cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0'>
        <tr>
            <td>
              Se ha generado una nueva solicitud de soporte
            </td>
        </tr>
<br>
<hr>
<br>
        <tr>
           <td>
            <b>Título:</b> {CapitalizeFirstLetter(request.Title)}
            </td>
        </tr>
        <tr>
           <td>
            <b>Descripción:</b> {CapitalizeFirstLetter(request.Description)}
            </td>
        </tr>
        <tr>
           <td>
            <b>Categoría:</b> {CapitalizeFirstLetter(user?.Cat)}
            </td>
        </tr>
        <tr>
           <td>
            <b>Sub-Categoría:</b> {CapitalizeFirstLetter(user?.subCat)}
            </td>
        </tr>
        <tr>
           <td>
            <b>Prioridad:</b> {CapitalizeFirstLetter(user?.priority)}
            </td>
        </tr>
<br>
<hr>
<br>
        <tr>
           <td>
            <b>Usuario:</b> {userFrom?.FirstName} {userFrom?.LastName}
            </td>
        </tr>
        <tr>
           <td>
            <b>Oficina:</b> {userFrom?.Branch?.BranchName}
            </td>
        </tr>
    </table>
<br>
<br>
<hr>
<br>
<br>
{firmaHtml}
<br>
<br>
{mensajeConfidencialidad}
</body>
</html>";
                string smsMessage = $"Nueva solicitud de soporte:\n" +
                    $"Titulo: {CapitalizeFirstLetter(request.Title)}\n" +
                    $"Descripcion: {CapitalizeFirstLetter(request.Description)}\n" +
                    $"Categoria: {CapitalizeFirstLetter(user?.Cat)}\n" +
                    $"Sub-Categoria: {CapitalizeFirstLetter(user?.subCat)}\n" +
                    $"Prioridad: {CapitalizeFirstLetter(user?.priority)}\n" +
                    $"\n" +
                    $"Usuario: {userFrom?.Email}\n" +
                    $"Oficina: {userFrom?.Branch?.BranchName}\n";
                string codigoPais = "504";
                foreach (var item in users)
                {
                    string cellPhone = codigoPais + item.cellPhone;
                    //Enviar mensaje al cel
                    var dtoSms = new DtoSms
                    {
                        Misdn = cellPhone,
                        Message = smsMessage
                    };
                    await _smsService.SendMessage(dtoSms);
                    //Enviar correo al usuario asignado
                    var dtoEmail = new DtoEmail
                    {
                        To = item.Email.Trim(),
                        Subject = "Nueva solicitud de soporte",
                        Body = cuerpoTxt,
                        Attachments = request.Attachments.Select(a => new EmailAttachment
                        {
                            FileName = a.FileName,
                            FileData = a.FileData,
                            ContentType = a.ContentType
                        }).ToList()
                    };
                    await _emailService.SendEmailAttachments(dtoEmail);
                }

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
        public static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }
    }
}
