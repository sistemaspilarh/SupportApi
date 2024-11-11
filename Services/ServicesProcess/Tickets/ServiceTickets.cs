using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportApi.Models;
using SupportApi.Models.DTO;
using SupportApi.Services.EmailService;
using SupportApi.Services.SmsService;
using SupportApi.Services.ProcessQueue;
using System.Text;
using Microsoft.Identity.Client;
using System.Linq;

namespace SupportApi.Services.ServicesProcess.Tickets
{
    public class ServiceTickets : IServiceTickets
    {
        private readonly SupportPilarhContext _context;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IBackgroundProcess _taskQueue;
        private readonly ILogger<ServiceTickets> _logger;

        public ServiceTickets(SupportPilarhContext context, IEmailService emailService, ISmsService smsService, IBackgroundProcess taskQueue, ILogger<ServiceTickets> logger)
        {
            _context = context;
            _emailService = emailService;
            _smsService = smsService;
            _taskQueue = taskQueue;
            _logger = logger;
        }

        private readonly string firmaHtml = $@"
<table style='font-family: Segoe UI, Arial, sans-serif; font-size: 14px; color: #000000; border-radius: 20px; background-color: #f0f0f0; padding: 5px;'>
    <tr>
        <td style='padding: 10px;'>
            <p style='font-weight: bold; margin: 0; font-size: 16px;'>INFORMÁTICA</p>
            <p style='margin: 0;'>PILARH OPDF</p> 
            <p style='margin: 5px 0;'>Correo Electrónico: <a href='mailto:sistemas@pilarh-opdf.org' style='color: #1a0dab;'>sistemas@pilarh-opdf.org</a></p> 
            <p style='margin: 5px 0;  font-weight: bold;'>Teléfonos:</p>
            <ul style='list-style-type: none; padding-left: 0; margin: 5px 0;'>
                <li style='margin: 0;'>+504-2662-3548</li>
                <li style='margin: 0;'>+504-2662-5758</li>
                <li style='margin: 0;'>+504-2662-5663</li>
                <li style='margin: 0;'>+504-2662-2749</li>
                <li style='margin: 0;'>+504-2662-0723</li>
            </ul>
            <p style='margin: 5px 0; font-weight: bold;'>Extensiones:</p>
            <ul style='list-style-type: none; padding-left: 0; margin: 5px 0;'>
                <li style='margin: 0;'>Ext: 107</li>
                <li style='margin: 0;'>Ext: 108</li>
            </ul>
        </td>
    </tr>
</table>";
        private readonly string mensajeConfidencialidad = @"
<p style='font-family: Segoe UI, Arial, sans-serif; font-size: 12px; color: #555555;'>
    Este mensaje y sus archivos adjuntos pueden contener información confidencial de PILARH OPDF. 
    Si usted no es el destinatario previsto, por favor notifíquenos de inmediato y elimine este mensaje. 
    Cualquier uso no autorizado de su contenido está prohibido.
</p>";

        public async Task<ActionResult<object>> CreateTicket(DtoTicket request)
        {
            var response = new CreateTicketResponseDto();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var ticket = new Ticket
                {
                    CreatedUser = request.CreatedUser,
                    CategoryId = request.CategoryID,
                    Title = request.Title.Trim().ToUpper(),
                    Description = request.Description.Trim().ToUpper(),
                    StatusId = request.StatusId,
                    CreatedAt = DateTime.Now,
                };

                _context.Tickets.Add(ticket);
                await _context.SaveChangesAsync();

                //Agregar adjuntos
                if (request.Attachments != null)
                {
                    if (request.Attachments.Count > 0)
                    {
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
                    }
                }

                await _context.SaveChangesAsync();

                //guardar en la tabla del historial del ticket
                var ticketHistory = new TicketStatusHistory
                {
                    TicketId = ticket.Id,
                    Coment = request.Description.Trim().ToUpper(),
                    NewStatusId = request.StatusId,
                    ProcessedAt = DateTime.Now,
                    ProcessedBy = request.ProcessedBy
                };
                _context.TicketStatusHistories.Add(ticketHistory);

                await _context.SaveChangesAsync();

                //find users assigned to the functions category
                var users = (from fc in _context.FunctionCategories
                             join uf in _context.UserFunctions on fc.FunctionId equals uf.FunctionId
                             join u in _context.Users on uf.UserId equals u.Id
                             join ur in _context.UserRoles on u.Id equals ur.UserId
                             join r in _context.Roles on ur.RoleId equals r.Id
                             where fc.CategoryId == request.CategoryID
                             && uf.State == true
                             && fc.State == true
                             && u.State == true
                             && (r.RolName == "Administrador" || r.RolName == "Operativo") //Filtro por roles a los usuarios que les tiene que llegar el correo si su cargo esta relacionado con la categoria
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
                             }).ToList();
                var user = users.FirstOrDefault();
                var userFrom = _context.Users.Where(u => u.Id == request.CreatedUser).Include(u => u.Branch).FirstOrDefault();
                var uniqueContacts = users
                          .Select(u => new { u.Email, u.CellPhone })
                          .Distinct()
                          .ToList();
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

                //creo el mensaje para el movil
                var sb = new StringBuilder();
                sb.AppendLine($"Nueva solicitud de soporte:");
                sb.AppendLine($"Titulo: {CapitalizeFirstLetter(request.Title)}");
                sb.AppendLine($"Descripcion: {CapitalizeFirstLetter(request.Description)}");
                sb.AppendLine($"Categoria: {CapitalizeFirstLetter(user?.Cat)}");
                sb.AppendLine($"Sub-Categoria: {CapitalizeFirstLetter(user?.subCat)}");
                sb.AppendLine($"Prioridad: {CapitalizeFirstLetter(user?.priority)}");
                sb.AppendLine($"Usuario: {userFrom?.Email}");
                sb.AppendLine($"Oficina: {userFrom?.Branch?.BranchName}");

                string smsMessage = sb.ToString();

                string codigoPais = "504";

                if (uniqueContacts.Count > 0)
                {
                    foreach (var item in uniqueContacts)
                    {
                        string cellPhone = codigoPais + item.CellPhone;
                        // Agregar tareas de envío de mensajes y correos a la cola
                        _taskQueue.EnqueueTask(async token =>
                        {
                            // Enviar SMS
                            await SendSms(cellPhone, smsMessage);

                            // Enviar correo electrónico
                            await SendEmail(request, item.Email, cuerpoTxt, "Nueva solicitud de soporte");
                        });
                    }
                    await transaction.CommitAsync();
                    // Respuesta exitosa
                    response.Message = "Se registró con éxito";
                    response.Code = 200;
                    _logger.LogInformation("Informativo - Método: {MethodName} - Se creó con éxito el ticket con id: {idTicket}", nameof(CreateTicket), ticket.Id);
                    return response;
                }
                else
                {
                    await transaction.RollbackAsync();
                    response.Message = "Error creando el ticket";
                    response.Code = 400;
                    _logger.LogWarning("Método: {MethodName} - Error creando el ticket para el usuario: {UserAssigned} , no se encontraron usuarios asignados para procesar la categoría del ticket. Categoría: {CatName}", nameof(CreateTicket), userFrom?.Email, user?.Cat);
                    return response;
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                response.Message = "Error creando el ticket.";
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error creando el ticket. Error: {exMessage}", nameof(CreateTicket), ex.Message.ToString());
                return response;
            }
        }
        public async Task<ActionResult<object>> ProcessTicket(ProcessTicket request)
        {
            var response = new CreateTicketResponseDto();

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var ticket = await _context.Tickets.Include(s => s.Status).FirstOrDefaultAsync(t => t.Id == request.TicketId);

                if (ticket == null)
                {
                    await transaction.RollbackAsync();
                    response.Message = "Error creando el ticket";
                    response.Code = 400;
                    _logger.LogError("Método: {MethodName} - Error procesando el ticket, no se encontro información del ticket. ID del ticket: {idTicket}", nameof(ProcessTicket), request.TicketId);
                    return response;
                }
                //Estado anterior
                int? previousStatudId = ticket.StatusId;
                var previousStatus = await _context.Statuses.FirstOrDefaultAsync(s => s.Id == previousStatudId);
                var newStatus = await _context.Statuses.FirstOrDefaultAsync(s => s.Id == request.StatusId);

                //Actualizar al nuevo estado
                ticket.StatusId = request.StatusId;
                ticket.UpdatedAt = DateTime.Now;
                _context.Tickets.Update(ticket);

                //Registrar el cambio en la tabla del historial del ticket
                var statusHistory = new TicketStatusHistory
                {
                    TicketId = request.TicketId,
                    Coment = request.Coment.Trim().ToUpper(),
                    ComentSolution = request.ComentSolution.Trim().ToUpper(),
                    PreviousStatusId = previousStatudId,
                    NewStatusId = request.StatusId,
                    ProcessedAt = DateTime.Now,
                    ProcessedBy = request.ProcessedBy
                };
                _context.TicketStatusHistories.Add(statusHistory);
                await _context.SaveChangesAsync();

                var userAssigned = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.ProcessedBy);
                // valido si el estado que viene es igual a atendido y que ademas de eso el estado previo
                // sea diferente de atendido con esto se que el ticket no estaba asignado y lo asigno
                if (request.StatusId == 2 && previousStatudId == 1)
                {
                    var ticketAssigment = new TicketAssigment
                    {
                        TicketId = request.TicketId,
                        UserId = userAssigned?.Id,
                        State = true,
                        CreatedAt = DateTime.Now,
                        CreatedUser = request.ProcessedBy
                    };
                    _context.TicketAssigments.Add(ticketAssigment);
                    await _context.SaveChangesAsync();
                }

                //valido que el estado previo sea igual a atendido y ademas el estado que recibo sea tambien igual a atendido
                //con esto aseguro que se registren los documentos adjuntos con isTechSolution=false lo que me indica que el ticket aun no se ha finalizado
                //y no registro adjuntos de una solucion tecnica
                if (previousStatudId == 2 && request.StatusId == 2)
                {
                    //Agregar adjuntos
                    if (request.Attachments != null)
                    {
                        if (request.Attachments.Count > 0)
                        {
                            foreach (var file in request.Attachments)
                            {
                                var ticketAttachmentHistory = new TicketAttachmentHistory
                                {
                                    TicketHistoryId = statusHistory.Id,
                                    FileName = file.FileName,
                                    ContentType = file.ContentType,
                                    FileData = file.FileData,
                                    IsTechSolution = false,
                                    CreatedAt = DateTime.Now
                                };
                                _context.TicketAttachmentHistories.Add(ticketAttachmentHistory);
                            }
                            await _context.SaveChangesAsync();
                        }
                    }
                }
                //valido que el estado previo sea igual a atendido y que ademas el estado que viene sea igual a 'finalizado'
                //esto me permite poder saber que el ticket se esta finalizando

                if (previousStatudId == 2 && request.StatusId == 3)
                {
                    //Agregar adjuntos del usuario
                    if (request.Attachments != null)
                    {
                        if (request.Attachments.Count > 0)
                        {
                            foreach (var file in request.Attachments)
                            {
                                var ticketAttachmentHistory = new TicketAttachmentHistory
                                {
                                    TicketHistoryId = statusHistory.Id,
                                    FileName = file.FileName,
                                    ContentType = file.ContentType,
                                    FileData = file.FileData,
                                    IsTechSolution = false,
                                    CreatedAt = DateTime.Now
                                };
                                _context.TicketAttachmentHistories.Add(ticketAttachmentHistory);
                            }
                            await _context.SaveChangesAsync();
                        }
                    }
                    //Agregar adjuntos de la solucion tecnica
                    if (request.AttachmentsTechSolution != null)
                    {
                        if (request.AttachmentsTechSolution.Count > 0)
                        {
                            foreach (var file in request.AttachmentsTechSolution)
                            {
                                var ticketAttachmentHistory = new TicketAttachmentHistory
                                {
                                    TicketHistoryId = statusHistory.Id,
                                    FileName = file.FileName,
                                    ContentType = file.ContentType,
                                    FileData = file.FileData,
                                    IsTechSolution = true,
                                    CreatedAt = DateTime.Now
                                };
                                _context.TicketAttachmentHistories.Add(ticketAttachmentHistory);
                            }
                            await _context.SaveChangesAsync();
                        }
                    }

                }
                await transaction.CommitAsync();
                string cuerpoTxt = "";
                var sb = new StringBuilder();
                string subject = "";
                var cat = await _context.Categories.FirstOrDefaultAsync(c => c.Id == ticket.CategoryId);
                //realizo validaciones para el envio de mensajeria
                //1. Valido si el ticket se esta atendiendo
                if (request?.StatusId == 2 && previousStatudId == 1)
                {
                    cuerpoTxt = $@"
<html>
<body>
    <table cellpadding='0' cellspacing='0'>
        <tr>
            <td>
              Su ticket es atendido por: {request.ProcessedBy}
            </td>
        </tr>
        <tr>
            <td>
              Fecha y hora: {DateTime.Now}
            </td>
        </tr>
<br>
<hr>
<br>
        <tr>
            <td>
              <u><b>Información del ticket.</b></u>
            </td>
        </tr>
        <tr>
           <td>
            <b>Título:</b> {CapitalizeFirstLetter(ticket?.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Descripción:</b> {CapitalizeFirstLetter(ticket?.Description ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Categoría:</b> {CapitalizeFirstLetter(cat?.CategoryName ?? "")}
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
                    subject = "Ticket atendido";
                    sb.AppendLine($"Su ticket es atendido por:");
                    sb.AppendLine($"{request.ProcessedBy.ToLower()}");
                    sb.AppendLine($"Ticket: {CapitalizeFirstLetter(ticket?.Title ?? "")}");
                }
                //2. valido que solo sea una respuesta al usuario
                if (request?.StatusId == 2 && previousStatudId == 2)
                {
                    cuerpoTxt = $@"
<html>
<body>
    <table cellpadding='0' cellspacing='0'>
        <tr>
            <td>
              Respuesta: {request.Coment}
            </td>
        </tr>
        <tr>
            <td>
              Fecha y hora: {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td>
              Atendido por: {request.ProcessedBy}
            </td>
        </tr
<br>
<hr>
<br>
        <tr>
            <td>
              <u><b>Información del ticket.</b></u>
            </td>
        </tr>
        <tr>
           <td>
            <b>Título:</b> {CapitalizeFirstLetter(ticket?.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Descripción:</b> {CapitalizeFirstLetter(ticket?.Description ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Categoría:</b> {CapitalizeFirstLetter(cat?.CategoryName ?? "")} 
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
                    subject = "Respuesta de soporte";
                    sb.AppendLine($"Respuesta:");
                    sb.AppendLine($"{CapitalizeFirstLetter(request?.Coment ?? "")}");
                    sb.AppendLine($"Ticket: {CapitalizeFirstLetter(ticket?.Title ?? "")}");
                    sb.AppendLine($"atte. {request?.ProcessedBy.ToLower()}");
                }
                //3. valido que el ticket se esta finalizando
                if (request?.StatusId == 3)
                {
                    cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0'>
        <tr>
            <td>
              <u><b>Ticket Finalizado.</b></u>
            </td>
        </tr>
        <tr>
            <td>
              Respuesta: {request.Coment}
            </td>
        </tr>
        <tr>
            <td>
              Fecha y hora: {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td>
              Atendido por: {request.ProcessedBy}
            </td>
        </tr
<br>
<hr>
<br>
        <tr>
            <td>
              <u><b>Información del ticket.</b></u>
            </td>
        </tr>
        <tr>
           <td>
            <b>Título:</b> {CapitalizeFirstLetter(ticket?.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Descripción:</b> {CapitalizeFirstLetter(ticket?.Description ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Categoría:</b> {CapitalizeFirstLetter(cat?.CategoryName ?? "")}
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
                    subject = "Ticket Finalizado";
                    sb.AppendLine($"Ticket Finalizado:");
                    sb.AppendLine($"{CapitalizeFirstLetter(request?.Coment ?? "")}");
                    sb.AppendLine($"Ticket: {CapitalizeFirstLetter(ticket?.Title ?? "")}");
                    sb.AppendLine($"atte. {request?.ProcessedBy.ToLower()}");
                }
                //4. valido que el ticket se esta devolviendo
                if (request?.StatusId == 4)
                {
                    cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0'>
        <tr>
            <td>
              <u><b>Ticket Devuelto.</b></u>
            </td>
        </tr>
        <tr>
            <td>
              Motivo: {request.Coment}
            </td>
        </tr>
        <tr>
            <td>
              Fecha y hora: {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td>
              Atendido por: {request.ProcessedBy}
            </td>
        </tr
<br>
<hr>
<br>
        <tr>
            <td>
              <u><b>Información del ticket.</b></u>
            </td>
        </tr>
        <tr>
           <td>
            <b>Título:</b> {CapitalizeFirstLetter(ticket?.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Descripción:</b> {CapitalizeFirstLetter(ticket?.Description ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Categoría:</b> {CapitalizeFirstLetter(cat?.CategoryName ?? "")}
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
                    subject = "Ticket Devuelto";
                    sb.AppendLine($"Ticket Devuelto:");
                    sb.AppendLine($"Motivo: {CapitalizeFirstLetter(request?.Coment ?? "")}");
                    sb.AppendLine($"Ticket: {CapitalizeFirstLetter(ticket?.Title ?? "")}");
                    sb.AppendLine($"atte. {request?.ProcessedBy.ToLower()}");
                }

                //creo el mensaje para el movil

                string smsMessage = sb.ToString();

                string codigoPais = "504";


                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == ticket.CreatedUser);

                if (user != null)
                {
                    // Agregar tareas de envío de mensajes y correos a la cola
                    _taskQueue.EnqueueTask(async token =>
                    {
                        if (user?.CellPhone != null)
                        {
                            string cellPhone = codigoPais + user?.CellPhone;
                            // Enviar SMS                        
                            await SendSms(cellPhone, smsMessage);
                        }
                        if (user?.Email != null)
                        {
                            // Enviar correo electrónico realizando validaciones para enviar adjuntos
                            if (request.Attachments != null)
                            {
                                await SendEmailAttachments(request, user.Email, cuerpoTxt, subject);
                            }
                            else
                            {
                                await SendEmailNormal(user.Email, cuerpoTxt, subject);
                            }
                        }
                    });
                }

                response.Message = "Se registró con éxito";
                response.Code = 200;
                _logger.LogInformation("Informativo - Método: {MethodName} - Se procesó con éxito el ticket con id: {idTicket} - Estado previo: {prevStatus} - Estado nuevo: {newStatus}", nameof(ProcessTicket), request?.TicketId, previousStatus?.StatusName, newStatus?.StatusName);
                return response;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                response.Message = "Error creando el ticket";
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error procesando el ticket - ID del ticket: {idTicket} - Error: {exMessage}", nameof(ProcessTicket), request.TicketId, ex.Message.ToString());
                return response;
            }

        }
        public async Task<ActionResult<object>> ReasignTicket(int idTicket, int idNewUser, string user)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                var ticketAssigment = await _context.TicketAssigments.FirstOrDefaultAsync(ta => ta.TicketId == idTicket);
                if (ticketAssigment != null)
                {
                    ticketAssigment.UserId = idNewUser;
                    await _context.SaveChangesAsync();

                    //obtengo el correo del usuaro nuevo y la info del ticket
                    var ticket = await _context.Tickets.FindAsync(idTicket);
                    if (ticket != null)
                    {
                        var userFrom = _context.Users.Where(u => u.Id == ticket.CreatedUser).Include(u => u.Branch).FirstOrDefault();
                        var newUser = await _context.Users.FindAsync(idNewUser);

                        string cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0'>
        <tr>
            <td>
              Se le ha reasignado un nuevo ticket:
            </td>
        </tr>
        <tr>
            <td>
              Procesado por: {user}
            </td>
        </tr>
<br>
<hr>
<br>
        <tr>
           <td>
            <b>Título:</b> {CapitalizeFirstLetter(ticket.Title ?? "N/A")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Descripción:</b> {CapitalizeFirstLetter(ticket.Description ?? "N/A")}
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
                        string cuerpoToUserTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0'>
        <tr>
            <td>
              Su ticket ahora esta siendo atendido por: {newUser?.Email ?? "N/A"}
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
                        //creo el mensaje para el movil
                        var sb = new StringBuilder();
                        sb.AppendLine($"Se le ha reasignado un ticket:");
                        sb.AppendLine($"Titulo: {CapitalizeFirstLetter(ticket.Title ?? "N/A")}");
                        sb.AppendLine($"Descripcion: {CapitalizeFirstLetter(ticket.Description ?? "N/A")}");
                        sb.AppendLine($"Usuario: {newUser?.Email}");
                        sb.AppendLine($"Oficina: {newUser?.Branch?.BranchName}");

                        var sbToUser = new StringBuilder();
                        sbToUser.AppendLine($"Su ticket ahora esta siendo atendido por:");
                        sbToUser.AppendLine($"{CapitalizeFirstLetter(newUser?.Email ?? "N/A")}");

                        string smsMessage = sb.ToString();
                        string smsToUser = sbToUser.ToString();

                        string codigoPais = "504";

                        if (newUser != null)
                        {
                            string cellPhone = codigoPais + newUser.CellPhone;
                            string cellPhoneUser = codigoPais + userFrom?.CellPhone;
                            // Agregar tareas de envío de mensajes y correos a la cola
                            _taskQueue.EnqueueTask(async token =>
                            {
                                // Enviar SMS
                                await SendSms(cellPhone, smsMessage);
                                await SendSms(cellPhoneUser, smsToUser);

                                // Enviar correo electrónico
                                await SendEmailNormal(newUser.Email, cuerpoTxt, "Reasignación de Ticket");
                                await SendEmailNormal(userFrom?.Email ?? "", cuerpoToUserTxt, "Reasignación de Ticket");
                            });
                        }
                    }
                    response.Message = "Se reasignó con éxito";
                    response.Code = 200;
                    return response;
                } else
                {
                    response.Message = "No se puede reasignar si no hay usuario asignado.";
                    response.Code = 400;
                    return response;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error reasignando el ticket: {idTicket} | Procesado por: {user} - Error: {exMessage}", nameof(ReasignTicket), idTicket, user, ex.Message.ToString());
                response.Message = "Error: " + ex.Message;
                response.Code = 400;
                return response;
            }
        }
        public async Task<ActionResult<object>> CreateManualTicket(DtoManualTicket request)
        {
            var response = new CreateTicketResponseDto();

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                // Validaciones preliminares
                if (string.IsNullOrEmpty(request.UserAttendId.ToString()) || string.IsNullOrEmpty(request.SubCatId.ToString()) ||
                    string.IsNullOrEmpty(request.Title) || string.IsNullOrEmpty(request.Description))
                {
                    response.Message = "Faltan campos obligatorios";
                    response.Code = 400;
                    return response;
                }

                var ticket = new Ticket
                {
                    CreatedUser = request.UserAttendId,
                    CategoryId = request.SubCatId,
                    Title = request.Title.Trim().ToUpper(),
                    Description = request.Description.Trim().ToUpper(),
                    StatusId = 5,
                    CreatedAt = DateTime.Now,
                };
                _context.Tickets.Add(ticket);
                await _context.SaveChangesAsync();
                //Agregar adjuntos del usuario (si existen)
                if (request.AttachmentsUser?.Count > 0)
                {
                    foreach (var file in request.AttachmentsUser)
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
                }
                // Guardar el historial de estado (Ingresado)
                await AddTicketStatusHistory(ticket.Id, request.Description.Trim().ToUpper(), 1, null, request.ProcessedBy);
                // Guardar el siguiente estado (Atendido)
                await AddTicketStatusHistory(ticket.Id, $"Ticket atendido por {request.UserAttendEmail}", 2, 1, request.ProcessedBy);
                // Guardar el estado final (Finalizado)
                var finalTicketHistory = await AddTicketStatusHistory(ticket.Id, request.UserResponse.Trim().ToUpper(), 3, 2, request.ProcessedBy);
                //agrego adjuntos que van en la finalizacion del ticket
                if (request.AttachmentsSolution?.Count > 0)
                {
                    foreach (var file in request.AttachmentsSolution)
                    {
                        var ticketAttachmentHistory = new TicketAttachmentHistory
                        {
                            TicketHistoryId = finalTicketHistory.Id,
                            FileName = file.FileName,
                            ContentType = file.ContentType,
                            FileData = file.FileData,
                            IsTechSolution = false,
                            CreatedAt = DateTime.Now
                        };
                        _context.TicketAttachmentHistories.Add(ticketAttachmentHistory);
                    }
                    await _context.SaveChangesAsync();
                }

                //por ultimo lleno la tabla donde se asigna al usuario que atiende
                var userAssigned = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.ProcessedBy);
                if (userAssigned != null)
                {
                    var ticketAssigment = new TicketAssigment
                    {
                        TicketId = ticket.Id,
                        UserId = userAssigned.Id,
                        State = true,
                        CreatedAt = DateTime.Now,
                        CreatedUser = request.ProcessedBy
                    };
                    _context.TicketAssigments.Add(ticketAssigment);
                    await _context.SaveChangesAsync();
                }


                var Cat = await _context.Categories.FirstOrDefaultAsync(c => c.Id == request.SubCatId);

                //Mensaje para el usuario
                string cuerpoTxt = $@"
<html>
<body>
    <table cellpadding='0' cellspacing='0'>
        <tr>
            <td>
              Se ha registrado una solicitud de soporte.
            </td>
        </tr>
<br>
<hr>
<br>
        <tr>
            <td>
              Descripción: {request.Description}
            </td>
        </tr>
        <tr>
            <td>
              Respuesta: {request.UserResponse}
            </td>
        </tr>
        <tr>
            <td>
              Fecha y hora: {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td>
              Atendido por: {request.ProcessedBy}
            </td>
        </tr
<br>
<hr>
<br>
        <tr>
            <td>
              <u><b>Información del ticket.</b></u>
            </td>
        </tr>
        <tr>
           <td>
            <b>Título:</b> {CapitalizeFirstLetter(ticket?.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Descripción:</b> {CapitalizeFirstLetter(ticket?.Description ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Categoría:</b> {CapitalizeFirstLetter(Cat?.CategoryName ?? "")} 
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
                var sb = new StringBuilder();
                string subject = "Registro de soporte";
                sb.AppendLine($"Se registro un nuevo ticket:");
                sb.AppendLine($"Ticket: {CapitalizeFirstLetter(ticket?.Title ?? "")}");
                sb.AppendLine($"{CapitalizeFirstLetter(request?.Description ?? "")}");
                sb.AppendLine($"Respuesta: ");
                sb.AppendLine($"{CapitalizeFirstLetter(request.UserResponse)}");
                sb.AppendLine($"Atte. {request?.ProcessedBy.ToLower()}");

                string smsMessage = sb.ToString();

                string codigoPais = "504";

                //find users administrators and operatives
                var users = (from u in _context.Users
                             join ur in _context.UserRoles on u.Id equals ur.UserId
                             join r in _context.Roles on ur.RoleId equals r.Id
                             where u.State == true
                             && (r.RolName == "Administrador" || r.RolName == "Operativo") //Filtro por roles a los usuarios que les tiene que llegar el correo
                             select new
                             {
                                 u.Email,
                                 u.FirstName,
                                 u.CellPhone,
                                 cellPhone = u.CellPhone,
                             }).ToList();

                var uniqueContacts = users
                   .Select(u => new { u.Email, u.CellPhone })
                   .Distinct()
                   .ToList();

                if (uniqueContacts.Count > 0)
                {
                    foreach (var item in uniqueContacts)
                    {
                        string cellPhone = codigoPais + item.CellPhone;
                        // Agregar tareas de envío de mensajes y correos a la cola
                        _taskQueue.EnqueueTask(async token =>
                        {
                            // Enviar SMS
                            await SendSms(cellPhone, smsMessage);

                            // Enviar correo electrónico
                            await SendEmailTM(request, item.Email, cuerpoTxt, subject);
                        });
                    }
                    await transaction.CommitAsync();
                    // Respuesta exitosa
                    response.Message = "Se registró con éxito";
                    response.Code = 200;
                    _logger.LogInformation("Informativo - Método: {MethodName} - Se registró con éxito el ticket con id: {idTicket} - Procesa: {processedBy}", nameof(CreateManualTicket), ticket?.Id, request?.ProcessedBy);
                    return response;
                }
                else
                {
                    await transaction.RollbackAsync();
                    response.Message = "Error registrando el ticket";
                    response.Code = 400;
                    _logger.LogWarning("Método: {MethodName} - Error registrando el ticket para el usuario: {UserAssigned} , no se encontraron usuarios con rol administradores u operativos", nameof(CreateManualTicket), request?.UserAttendEmail);
                    return response;
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                response.Message = "Ocurrió un error durante el registro del ticket";
                response.Code = 500;
                _logger.LogError("Método: {MethodName} - Error registrando el ticket - Usuario: {userEmail} - Error: {exMessage}", nameof(CreateManualTicket), request.UserAttendEmail, ex.Message.ToString());
                return response;
            }
        }
        public async Task<IEnumerable<dynamic>> GetTicketsList(int userId)
        {
            try
            {
                var list = from t in _context.Tickets
                           .Where(t => t.CreatedUser == userId)
                           join cu in _context.Users on t.CreatedUser equals cu.Id
                           join c in _context.Categories on t.CategoryId equals c.Id
                           join s in _context.Statuses on t.StatusId equals s.Id
                           join b in _context.Branches on cu.BranchId equals b.Id
                           join ta in _context.TicketAttachments on t.Id equals ta.TicketId into attachmentsGroup
                           join tua in _context.TicketAssigments on t.Id equals tua.TicketId into ticketAssigmentGroup
                           from tua in ticketAssigmentGroup.DefaultIfEmpty()
                           join ua in _context.Users on tua.UserId equals ua.Id into assignedUser
                           from ua in assignedUser.DefaultIfEmpty()
                           select new
                           {
                               t.Id,
                               t.CreatedAt,
                               t.Title,
                               t.Description,
                               c.CategoryName,
                               ParentCategory = c.Parent.CategoryName,
                               s.StatusName,
                               StatusId = s.Id,
                               b.BranchName,
                               cu.Email,
                               s.Orden,
                               assignedUser = ua.Email,
                               Attachments = attachmentsGroup.Select(ta => new
                               {
                                   ta.Id,
                                   ta.FileName,
                                   ta.ContentType
                               }).ToList() // Lista de adjuntos (puede estar vacía)

                           };
                var fLista = await list.ToListAsync();
                return fLista;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo lista de tickets - Error: {exMessage}", nameof(GetTicketsList), ex.Message.ToString());
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetTickestListAll()
        {
            try
            {
                var list = from t in _context.Tickets
                           join cu in _context.Users on t.CreatedUser equals cu.Id
                           join c in _context.Categories on t.CategoryId equals c.Id
                           join s in _context.Statuses on t.StatusId equals s.Id
                           join b in _context.Branches on cu.BranchId equals b.Id
                           join ta in _context.TicketAttachments on t.Id equals ta.TicketId into attachmentsGroup
                           join tua in _context.TicketAssigments on t.Id equals tua.TicketId into ticketAssigmentGroup
                           from tua in ticketAssigmentGroup.DefaultIfEmpty()
                           join ua in _context.Users on tua.UserId equals ua.Id into assignedUser
                           from ua in assignedUser.DefaultIfEmpty()
                           select new
                           {
                               t.Id,
                               t.CreatedAt,
                               t.Title,
                               t.Description,
                               c.CategoryName,
                               ParentCategory = c.Parent.CategoryName,
                               s.StatusName,
                               StatusId = s.Id,
                               s.Orden,
                               b.BranchName,
                               cu.Email,
                               assignedUser = ua.Email,
                               Attachments = attachmentsGroup.Select(ta => new
                               {
                                   ta.Id,
                                   ta.FileName,
                                   ta.ContentType
                               }).ToList() // Lista de adjuntos (puede estar vacía)
                           };
                var fLista = await list.ToListAsync();
                return fLista;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo lista de tickets - Error: {exMessage}", nameof(GetTickestListAll), ex.Message.ToString());
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetUserListAdmin()
        {
            var response = new CreateTicketResponseDto();
            try
            {
                var usersAdmn = await _context.Users
                    .Where(u => u.UserRoleUsers.Any(ur => ur.Role.RolName == "Administrador" || ur.Role.RolName == "Operativo"))
                    .ToListAsync();
                return usersAdmn;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo la lista de usuarios para reasignar. - Error: {exMessage}", nameof(GetUserListAdmin), ex.Message.ToString());
                throw;
            }
        }
        public async Task<TicketAttachments> GetFileById(int id)
        {
            try
            {
                var fileRecord = await _context.TicketAttachments.FirstOrDefaultAsync(f => f.Id == id);
                if (fileRecord == null)
                {
                    return null;
                }
                return new TicketAttachments
                {
                    Id = fileRecord.Id,
                    TicketID = fileRecord.TicketId,
                    FileName = fileRecord.FileName,
                    ContentType = fileRecord.ContentType,
                    FileData = fileRecord.FileData
                };
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo lista de archivos - Error: {exMessage}", nameof(GetFileById), ex.Message.ToString());
                throw;
            }
        }
        public async Task<TicketAttachments> GetFileMsgById(int id)
        {
            try
            {
                var fileRecord = await _context.TicketAttachmentHistories.FirstOrDefaultAsync(f => f.Id == id);
                if (fileRecord == null)
                {
                    return null;
                }
                return new TicketAttachments
                {
                    Id = fileRecord.Id,
                    TicketID = 0,
                    FileName = fileRecord.FileName,
                    ContentType = fileRecord.ContentType,
                    FileData = fileRecord.FileData
                };
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo lista de archivos - Error: {exMessage}", nameof(GetFileMsgById), ex.Message.ToString());
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetTicketHistory(int idTicket)
        {
            try
            {
                var list = from th in _context.TicketStatusHistories
                           .Where(th => th.TicketId == idTicket)
                           join ns in _context.Statuses on th.NewStatusId equals ns.Id into nsGroup
                           from ns in nsGroup.DefaultIfEmpty()
                           join ps in _context.Statuses on th.PreviousStatusId equals ps.Id into psGroup
                           from ps in psGroup.DefaultIfEmpty()
                           join ta in _context.TicketAttachmentHistories on th.Id equals ta.TicketHistoryId into attachmentsGroup
                           select new
                           {
                               th.Id,
                               th.TicketId,
                               th.Coment,
                               th.ComentSolution,
                               NewStatus = ns != null ? ns.StatusName : null,
                               PreviousStatus = ps != null ? ps.StatusName : null,
                               th.ProcessedBy,
                               th.ProcessedAt,
                               ns.Orden,
                               Attachments = attachmentsGroup.Select(a => new
                               {
                                   a.Id,
                                   a.FileName,
                                   a.ContentType,
                                   a.IsTechSolution
                               }).ToList()
                           };
                return await list.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo el historial del ticket con id: {idTicket} - Error: {exMessage}", nameof(GetTicketHistory), idTicket, ex.Message.ToString());
                throw;
            }
        }
        private async Task SendEmail(DtoTicket request, string email, string cuerpoTxt, string subject)
        {
            try
            {
                var dtoEmail = new DtoEmail
                {
                    To = email.Trim(),
                    Subject = subject,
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
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error enviando correo a la direccion {email} - Error: {exMessage}", nameof(SendEmail), email, ex.Message.ToString());
                throw;
            }

        }
        private async Task SendEmailTM(DtoManualTicket request, string email, string cuerpoTxt, string subject)
        {
            try
            {
                var dtoEmail = new DtoEmail
                {
                    To = email.Trim(),
                    Subject = subject,
                    Body = cuerpoTxt,
                    Attachments = request.AttachmentsUser.Select(a => new EmailAttachment
                    {
                        FileName = a.FileName,
                        FileData = a.FileData,
                        ContentType = a.ContentType
                    }).ToList()
                };
                await _emailService.SendEmailAttachments(dtoEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error enviando correo a la direccion {email} - Error: {exMessage}", nameof(SendEmail), email, ex.Message.ToString());
                throw;
            }

        }
        private async Task SendEmailAttachments(ProcessTicket request, string email, string cuerpoTxt, string subject)
        {
            try
            {
                var dtoEmail = new DtoEmail
                {
                    To = email.Trim(),
                    Subject = subject,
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
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error enviando correo con adjuntos a la direccion {email} - Error: {exMessage}", nameof(SendEmailAttachments), email, ex.Message.ToString());
                throw;
            }

        }
        private async Task SendEmailNormal(string email, string cuerpoTxt, string subject)
        {
            try
            {
                var dtoEmail = new DtoEmail
                {
                    To = email,
                    Subject = subject,
                    Body = cuerpoTxt,
                };
                await _emailService.SendEmail(dtoEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error enviando correo a la direccion {email} - Error: {exMessage}", nameof(SendEmailNormal), email, ex.Message.ToString());
                throw;
            }

        }
        private async Task SendSms(string cellPhone, string smsMessage)
        {
            try
            {
                var dtoSms = new DtoSms
                {
                    Misdn = cellPhone,
                    Message = smsMessage,
                };
                await _smsService.SendMessage(dtoSms);
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error enviando mensaje de texto al número: {numero} - Error: {exMessage}", nameof(SendEmailNormal), cellPhone, ex.Message.ToString());
                throw;
            }

        }
        public static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }
        private async Task<TicketStatusHistory> AddTicketStatusHistory(int ticketId, string comment, int statusId, int? prevStatusId, string processedBy)
        {
            var ticketHistory = new TicketStatusHistory
            {
                TicketId = ticketId,
                Coment = comment,
                PreviousStatusId = prevStatusId,
                NewStatusId = statusId,
                ProcessedAt = DateTime.Now,
                ProcessedBy = processedBy
            };
            _context.TicketStatusHistories.Add(ticketHistory);
            await _context.SaveChangesAsync();

            return ticketHistory; //Devuelvo el objeto persistido
        }
    }
}
