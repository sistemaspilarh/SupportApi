using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportApi.Models;
using SupportApi.Models.DTO;
using SupportApi.Services.EmailService;
using SupportApi.Services.SmsService;
using SupportApi.Services.ProcessQueue;
using System.Text;
using Microsoft.Data.SqlClient;
using MailKit.Net.Imap;

namespace SupportApi.Services.ServicesProcess.Tickets
{
    public class ServiceTickets : IServiceTickets
    {
        private readonly string masterKey;
        private readonly SupportPilarhContext _context;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IBackgroundProcess _taskQueue;
        private readonly ILogger<ServiceTickets> _logger;
        readonly SqlCommand cmd = new();
        public ServiceTickets(SupportPilarhContext context, IEmailService emailService, ISmsService smsService, IConfiguration config, IBackgroundProcess taskQueue, ILogger<ServiceTickets> logger)
        {
            _context = context;
            _emailService = emailService;
            _smsService = smsService;
            _taskQueue = taskQueue;
            _logger = logger;
            var masterKeySetting = config.GetSection("settings:masterKey").Value;
            if (masterKeySetting == null)
            {
                masterKey = "";
            }
            else
            {
                masterKey = masterKeySetting;
            }
        }

        private readonly string firmaHtml = $@"
<table style='font-family: Segoe UI, Arial, sans-serif; font-size: 12px; color: #2C3E50; border-radius: 20px; background-color: #f0f0f0; padding: 5px;'>
    <tr>
        <td >
            <p style='font-weight: bold; margin: 0; font-size: 16px;'>INFORMÁTICA</p>
            <p style='margin: 0;'>PILARH OPDF</p> 
            <p style='margin: 5px 0;'>Correo Electrónico: <a href='mailto:sistemas@pilarh-opdf.org' style='color: #1a0dab;'>sistemas@pilarh-opdf.org</a></p> 
            <p style='margin: 5px 0;  font-weight: bold;'>Teléfonos:</p>
            <ul style='list-style-type: none; padding-left: 0; margin: 5px 0;'>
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
            var urlLink = _context.Settings.Where(s => s.State == true).FirstOrDefault()?.UrlLink;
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
                    IsCreatedByUser = true,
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
                var users = (from fc in _context.FunctionCategories.AsNoTracking()
                             join uf in _context.UserFunctions.AsNoTracking() on fc.FunctionId equals uf.FunctionId
                             join u in _context.Users.AsNoTracking() on uf.UserId equals u.Id
                             join ur in _context.UserRoles.AsNoTracking() on u.Id equals ur.UserId
                             join r in _context.Roles.AsNoTracking() on ur.RoleId equals r.Id
                             where fc.CategoryId == request.CategoryID
                             && uf.State == true
                             && fc.State == true
                             && u.State == true
                             && ur.State == true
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
                var emailRequest = uniqueContacts
                     .Select(c => new ContactList
                     {
                         Email = c.Email,
                         CellPhone = c.CellPhone,
                     }).ToList();
                string cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px;'> 
        <tr>
            <td >
              Se ha generado un nuevo ticket de soporte para su atención.
            </td>
        </tr>
        <tr>
            <td >
              <b>ID del Ticket:</b> {ticket.Id}
            </td>
        </tr>
        <tr>
            <td >
              <b>Fecha y hora de creación:</b> {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td >
              <b>Solicitante:</b> {userFrom?.FirstName ?? ""} {userFrom?.LastName ?? ""}
            </td>
        </tr>
        <tr>
            <td >
              <b>Nivel de prioridad:</b> {user?.priority ?? ""} <!-- Si aplica -->
            </td>
        </tr>
         <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
        <tr>
            <td >
              <u><b>Información del ticket</b></u>
            </td>
        </tr>
        <tr>
           <td>
            <b>Título:</b> {CapitalizeFirstLetter(request.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Descripción:</b> {CapitalizeFirstLetter(request.Description ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Categoría:</b> {CapitalizeFirstLetter(user?.Cat ?? "")}
            </td>
        </tr>
 <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
        <tr>
           <td>
            Puedes ingresar al sistema en el siguiente enlace:
            </td>
        </tr>
        <tr>
           <td >
            <a href='{urlLink}/supportListAdm' style='color: #2980B9; text-decoration: none;'>Sistema de Soporte Pilarh</a>
            </td>
        </tr>
    </table>
 <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
{firmaHtml}
<br><br>
{mensajeConfidencialidad}
</body>
</html>";

                //creo el mensaje para el movil
                var sb = new StringBuilder();
                sb.AppendLine($"Nueva solicitud de soporte:");
                sb.AppendLine($"Ticket ID: {ticket.Id}");
                sb.AppendLine($"Descripcion: {CapitalizeFirstLetter(request.Description ?? "")}");
                sb.AppendLine($"Categoria: {CapitalizeFirstLetter(user?.Cat ?? "")}");
                sb.AppendLine($"Usuario: {userFrom?.Email}");
                sb.AppendLine($"Fecha y hora: {DateTime.Now}");

                string smsMessage = sb.ToString();

                string codigoPais = "504";
                string pushMsg = $@"El usuario {userFrom?.Email} solicita soporte.";
                if (uniqueContacts.Count > 0)
                {
                    foreach (var item in uniqueContacts)
                    {
                        var deviceToken = _context.UserDevices.Where(ud => ud.Email == item.Email).FirstOrDefault();
                        string cellPhone = codigoPais + item.CellPhone;
                        // Agregar tareas de envío de mensajes y correos a la cola
                        if (deviceToken != null)
                        {
                            await _emailService.SendNotificationAsync(deviceToken?.DeviceToken ?? "", "Nueva solicitud de soporte", pushMsg);
                        }
                    }
                    _taskQueue.EnqueueTask(async token =>
                    {
                        await SendEmailAList(request, "", cuerpoTxt, "Nueva solicitud de soporte", emailRequest);
                    });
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
                    response.Message = "No hay usuarios asigandos para atender la categoría, comuniquese con el administrador del sistema.";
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
                _logger.LogError("Método: {MethodName} - Error creando el ticket. Error: {exMessage}", nameof(CreateTicket), ex.InnerException?.ToString());
                return response;
            }
        }
        public async Task<ActionResult<object>> ProcessTicket(ProcessTicket request)
        {
            var response = new CreateTicketResponseDto();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var urlLink = _context.Settings.Where(s => s.State == true).FirstOrDefault()?.UrlLink;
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

                var ticketAssigement = await _context.TicketAssigments.FirstOrDefaultAsync(ta => ta.TicketId == request.TicketId);

                if (request.StatusId == 2 && ticketAssigement != null && request.IsAssign)
                {
                    await transaction.RollbackAsync();
                    response.Message = "El ticket ya esta siendo atendido por otra persona";
                    response.Code = 400;
                    return response;
                }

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

                    if (ticketAssigement == null)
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
                    else
                    {
                        await transaction.RollbackAsync();
                        response.Message = "El ticket ya esta siendo atendido por otra persona";
                        response.Code = 400;
                        return response;
                    }
                }

                //valido que el estado previo sea igual a atendido y ademas el estado que recibo sea tambien igual a atendido
                //con esto aseguro que se registren los documentos adjuntos con isTechSolution=false lo que me indica que el ticket aun no se ha resuelto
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
                //valido que el estado previo sea igual a atendido y que ademas el estado que viene sea igual a 'resuelto'
                //esto me permite poder saber que el ticket se esta finalizando

                if ((previousStatudId == 2 || previousStatudId == 4) && request.StatusId == 3)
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
                string pushMsg = "";
                var sb = new StringBuilder();
                string subject = "";
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == ticket.CreatedUser);
                var userDevice = await _context.UserDevices.FirstOrDefaultAsync(du => du.Email == user.Email);
                var cat = await _context.Categories.FirstOrDefaultAsync(c => c.Id == ticket.CategoryId);
                //realizo validaciones para el envio de mensajeria
                //1. Valido si el ticket se esta atendiendo
                if (request?.StatusId == 2 && previousStatudId == 1)
                {
                    pushMsg = $@"Su ticket con el ID {ticket?.Id} es atendido por {request.ProcessedBy.ToLower()}";

                    await _emailService.SendNotificationAsync(userDevice?.DeviceToken ?? "", "Ticket atendido", pushMsg);

                    cuerpoTxt = $@"
<html>
<body>
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px;'>
        <tr>
            <td >
              Su ticket de soporte con el ID <b>{ticket.Id}</b> es atendido por: {request.ProcessedBy}
            </td>
        </tr>
        <tr>
            <td >
              <b>Fecha y hora:</b> {DateTime.Now}
            </td>
        </tr>
        <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>      
        <tr>
            <td >
              <u><b>Información del ticket</b></u>
            </td>
        </tr>
        <tr>
           <td >
            <b>Título:</b> {CapitalizeFirstLetter(ticket?.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td >
            <b>Descripción:</b> {CapitalizeFirstLetter(ticket?.Description ?? "")}
            </td>
        </tr>
        <tr>
           <td >
            <b>Categoría:</b> {CapitalizeFirstLetter(cat?.CategoryName ?? "")}
            </td>
        </tr>
    </table>
<br><br>
<hr style='border: none; border-top: 1px solid #2C3E50;'>
<br><br>
{firmaHtml}
<br><br>
{mensajeConfidencialidad}
</body>
</html>";
                    subject = "Ticket atendido";
                    sb.AppendLine($"Su ticket es atendido por:");
                    sb.AppendLine($"{request.ProcessedBy.ToLower()}");
                    sb.AppendLine($"Ticket: {CapitalizeFirstLetter(ticket?.Title ?? "")}");
                    sb.AppendLine($"Fecha y hora:  {DateTime.Now}");
                }
                //2. valido que solo sea una respuesta al usuario
                if (request?.StatusId == 2 && previousStatudId == 2)
                {
                    var userAttend = await _context.TicketAssigments.Include(ta => ta.Ticket).FirstOrDefaultAsync(ta => ta.TicketId == ticket.Id);
                    cuerpoTxt = $@"
<html>
<body>
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px; width: 100%; max-width: 600px;'>
        <tr>
            <td>
              <b>Respuesta:</b> {request.Coment}
            </td>
        </tr>
        <tr>
            <td>
              <b>Fecha y hora:</b> {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td>
              <b>Atendido por:</b> {request.ProcessedBy}
            </td>
        </tr>
<br>
<hr>
<br>
        <tr>
            <td>
              <u><b>Información del ticket</b></u>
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
                    sb.AppendLine($"Fecha y hora: {DateTime.Now}");
                    sb.AppendLine($"atte. {request?.ProcessedBy.ToLower()}");
                }
                //3. valido que el ticket se esta resolviendo
                if (request?.StatusId == 3)
                {
                    pushMsg = $@"Su ticket con el ID {ticket?.Id} ha sido marcado como resuelto.";
                    await _emailService.SendNotificationAsync(userDevice?.DeviceToken ?? "", "Ticket resuelto", pushMsg);
                    cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px; width: 100%; max-width: 600px;'>
        <tr>
            <td >
              Le informamos que su ticket de soporte con el ID <b>{request.TicketId}</b> ha sido marcado como resuelto. 
              Si desea revisar la solución o tiene comentarios adicionales, puede acceder al enlace a continuación para ingresar al sistema:
            </td>
        </tr>
        <tr>
           <td >
            <a href='{urlLink}/supportList' style='color: #2980B9; text-decoration: none;'>Sistema de Soporte Pilarh</a>
            </td>
        </tr>
        <tr>
           <td >
            Si no recibimos ninguna respuesta en las próximas 24 horas, el ticket se cerrará automáticamente.
           </td>
       </tr>
        <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
        <tr>
            <td >
              <b>Fecha y hora:</b> {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td >
              <b>Atendido por:</b> {request.ProcessedBy}
            </td>
        </tr>
    </table>
<br><br>
<hr style='border: none; border-top: 1px solid #2C3E50;'>
<br><br>
{firmaHtml}
<br><br>
{mensajeConfidencialidad}
</body>
</html>";
                    subject = "Ticket resuelto";
                    sb.AppendLine($"Le informamos que su ticket de soporte con el ID {request.TicketId} ha sido marcado como resuelto.");
                    sb.AppendLine($"{CapitalizeFirstLetter(request?.Coment ?? "")}");
                    sb.AppendLine($"Fecha y hora: {DateTime.Now}");
                    sb.AppendLine($"atte. {request?.ProcessedBy.ToLower()}");
                }
                //4. valido que el ticket se esta devolviendo
                if (request?.StatusId == 4)
                {
                    cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px;'>
        <tr>
            <td>
              <b>Ticket Devuelto</b>
            </td>
        </tr>
        <tr>
            <td>
              <b>Motivo:</b> {request.Coment}
            </td>
        </tr>
        <tr>
            <td>
              <b>Fecha y hora:</b> {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td>
              <b>Atendido por:</b> {userAssigned?.Email ?? "Sin asignar"}
            </td>
        </tr>
<br>
<hr>
<br>
        <tr>
            <td>
              <u><b>Información del ticket</b></u>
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
                    sb.AppendLine($"Fecha y hora: {DateTime.Now}");
                }

                //creo el mensaje para el movil
                string smsMessage = sb.ToString();

                string codigoPais = "504";

                if (request?.StatusId == 4)
                {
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
                                //        await SendSms(cellPhone, smsMessage);

                                // Enviar correo electrónico
                                await SendEmailNormal(item.Email, cuerpoTxt, subject);
                            });
                        }
                    }
                }
                else
                {
                    if (user != null)
                    {
                        // Agregar tareas de envío de mensajes y correos a la cola
                        string userNameCell = "";
                        string userNameEmail = "";
                        if (request?.StatusId == 2 && previousStatudId == 2)
                        {
                            var userAttend = await _context.TicketAssigments
                                .Where(ta => ta.UserId != null & ta.TicketId == ticket.Id)
                                .Include(ta => ta.Ticket)
                                .Include(ta => ta.User).FirstOrDefaultAsync();
                            if (user?.Email == request?.ProcessedBy)
                            {
                                userNameCell = userAttend?.User?.CellPhone ?? "";
                                userNameEmail = userAttend?.User?.Email ?? "";
                            }
                            else
                            {
                                userNameCell = user?.CellPhone ?? "";
                                userNameEmail = user?.Email ?? "";
                            }
                        }
                        else
                        {
                            userNameCell = user?.CellPhone ?? "";
                            userNameEmail = user?.Email ?? "";
                        }
                        _taskQueue.EnqueueTask(async token =>
                        {
                            if (user?.CellPhone != null)
                            {
                                string cellPhone = codigoPais + userNameCell;
                                // Enviar SMS                        
                                await SendSms(cellPhone, smsMessage);
                            }
                            if (user?.Email != null)
                            {
                                // Enviar correo electrónico realizando validaciones para enviar adjuntos
                                if (request?.Attachments != null)
                                {
                                    await SendEmailAttachments(request, userNameEmail, cuerpoTxt, subject);
                                }
                                else
                                {
                                    await SendEmailNormal(userNameEmail, cuerpoTxt, subject);
                                }
                            }
                        });
                    }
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
                _logger.LogError("Método: {MethodName} - Error procesando el ticket - ID del ticket: {idTicket} - Error: {exMessage}", nameof(ProcessTicket), request.TicketId, ex.InnerException?.ToString());
                return response;
            }
        }
        public async Task<ActionResult<object>> CloseTicket(ProcessTicket request)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId);
                if (ticket == null)
                {
                    response.Message = "Error cerrando el ticket";
                    response.Code = 400;
                    _logger.LogError("Método: {MethodName} - Error cerrando el ticket - ID del ticket: {idTicket}", nameof(CloseTicket), request.TicketId);
                    return response;
                }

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

                string cuerpoTxt = "";
                var sb = new StringBuilder();
                string subject = "";
                var cat = await _context.Categories.FirstOrDefaultAsync(c => c.Id == ticket.CategoryId);
                cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px; width: 100%; max-width: 600px;'>
        <tr>
            <td>
              <u><b>Ticket Cerrado</b></u>
            </td>
        </tr>
        <tr>
            <td >
              El ticket con ID <b>{request.TicketId}</b> ha sido cerrado por el usuario.
            </td>
        </tr>
        <tr><td><hr style='border: none; border-top: 1px solid #2C3E50;'></td></tr>  
        <tr>
            <td >
              <b>Respuesta:</b> {request.Coment}
            </td>
        </tr>
        <tr>
            <td >
              <b>Fecha y hora de cierre:</b> {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td  >
              <b>Atendido por:</b> {request.ProcessedBy}
            </td>
        </tr>
        <tr><td><hr style='border: none; border-top: 1px solid #2C3E50;'></td></tr>
        <tr>
            <td>
              <u><b>Información del ticket.</b></u>
            </td>
        </tr>
        <tr>
           <td >
            <b>Título:</b> {CapitalizeFirstLetter(ticket?.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td >
            <b>Descripción:</b> {CapitalizeFirstLetter(ticket?.Description ?? "")}
            </td>
        </tr>
        <tr>
           <td >
            <b>Categoría:</b> {CapitalizeFirstLetter(cat?.CategoryName ?? "")}
            </td>
        </tr>
    </table>
    <br><br>
    <hr style='border: none; border-top: 1px solid #2C3E50;'>
    <br><br>
{firmaHtml}
<br>
{mensajeConfidencialidad}
</body>
</html>";
                subject = "Ticket Cerrado";
                sb.AppendLine($"Ticket Cerrado:");
                sb.AppendLine($"{CapitalizeFirstLetter(request?.Coment ?? "")}");
                sb.AppendLine($"Ticket: {CapitalizeFirstLetter(ticket?.Title ?? "")}");
                sb.AppendLine($"atte. {request?.ProcessedBy.ToLower()}");

                //creo el mensaje para el movil

                string smsMessage = sb.ToString();
                string codigoPais = "504";
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == ticket.CreatedUser);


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
                            //        await SendSms(cellPhone, smsMessage);

                            // Enviar correo electrónico
                            await SendEmailNormal(item.Email, cuerpoTxt, subject);
                        });
                    }

                    _taskQueue.EnqueueTask(async token =>
                    {
                        await SendEmailNormal(user.Email, cuerpoTxt, subject);
                    });
                }

                response.Message = "Se cerró con éxito";
                response.Code = 200;
                _logger.LogInformation("Informativo - Método: {MethodName} - Se cerró con éxito el ticket con id: {idTicket} - Estado previo: {prevStatus} - Estado nuevo: {newStatus}", nameof(CloseTicket), request?.TicketId, previousStatus?.StatusName, newStatus?.StatusName);
                return response;

            }
            catch (Exception ex)
            {
                response.Message = "Error cerrando el ticket";
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error cerrando el ticket - ID del ticket: {idTicket} - Error: {exMessage}", nameof(CloseTicket), request.TicketId, ex.InnerException?.ToString());
                return response;
            }

        }
        public async Task<ActionResult<object>> ReasignTicket(int idTicket, int idNewUser, string user)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                var urlLink = _context.Settings.Where(s => s.State == true).FirstOrDefault()?.UrlLink;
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
    <table cellpadding='0' cellspacing='0'  style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px;'>
        <tr>
            <td>
              Se le ha reasignado un nuevo ticket con ID <b>{ticket.Id}</b>:
            </td>
        </tr>
        <tr>
            <td>
              <b>Procesado por:</b> {user}
            </td>
        </tr>
<tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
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
<tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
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
        <tr>
            <td >
              Puede acceder al enlace a continuación para ingresar al sistema:
            </td>
        </tr>
        <tr>
           <td >
            <a href='{urlLink}/supportList' style='color: #2980B9; text-decoration: none;'>Sistema de Soporte Pilarh</a>
            </td>
        </tr>
    </table>
 <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
{firmaHtml}
<br><br>
{mensajeConfidencialidad}
</body>
</html>";
                        string cuerpoToUserTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px;'>
        <tr>
            <td>
              Su ticket con ID <b>{ticket.Id}</b> ahora esta siendo atendido por: <b>{newUser?.Email ?? "N/A"}</b>
            </td>
        </tr>
        <tr>
            <td >
              Puede acceder al enlace a continuación para ingresar al sistema:
            </td>
        </tr>
        <tr>
           <td >
            <a href='{urlLink}/supportList' style='color: #2980B9; text-decoration: none;'>Sistema de Soporte Pilarh</a>
            </td>
        </tr>
    </table>
 <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
{firmaHtml}
<br><br>
{mensajeConfidencialidad}
</body>
</html>";

                        //creo el mensaje para el movil
                        var sb = new StringBuilder();
                        sb.AppendLine($"Se le ha reasignado un ticket con ID {ticket.Id}:");
                        sb.AppendLine($"Descripcion: {CapitalizeFirstLetter(ticket.Description ?? "N/A")}");
                        sb.AppendLine($"Usuario: {userFrom?.Email}");
                        sb.AppendLine($"Oficina: {newUser?.Branch?.BranchName}");
                        sb.AppendLine($"Fecha y hora: {DateTime.Now}");

                        var sbToUser = new StringBuilder();
                        sbToUser.AppendLine($"Su ticket con ID {ticket.Id} ahora esta siendo atendido por:");
                        sbToUser.AppendLine($"{(newUser?.Email.ToLower() ?? "N/A")}");
                        sbToUser.AppendLine($"Fecha y hora: {DateTime.Now}");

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
                }
                else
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
            var urlLink = _context.Settings.Where(s => s.State == true).FirstOrDefault()?.UrlLink;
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

                var usuarioAtendido = await _context.Users.FindAsync(request.ProcessedBy);

                var ticket = new Ticket
                {
                    CreatedUser = request.ProcessedBy,
                    CategoryId = request.SubCatId,
                    Title = request.Title.Trim().ToUpper(),
                    Description = request.Description.Trim().ToUpper(),
                    StatusId = 3,
                    IsCreatedByUser = false,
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
                await AddTicketStatusHistory(ticket.Id, request.Description.Trim().ToUpper(), null, 1, null, usuarioAtendido?.Email ?? "");
                // Guardar el siguiente estado (Atendido)
                await AddTicketStatusHistory(ticket.Id, $"Ticket atendido por {request.UserAttendEmail}", null, 2, 1, request.UserAttendEmail);
                // Guardar el estado final (resuelto)
                var finalTicketHistory = await AddTicketStatusHistory(ticket.Id, request.UserResponse.Trim().ToUpper(), request.SResponse, 3, 2, request.UserAttendEmail);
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
                            IsTechSolution = true,
                            CreatedAt = DateTime.Now
                        };
                        _context.TicketAttachmentHistories.Add(ticketAttachmentHistory);
                    }
                    await _context.SaveChangesAsync();
                }
                //por ultimo lleno la tabla donde se asigna al usuario que atiende
                var userAssigned = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.UserAttendEmail);
                if (userAssigned != null)
                {
                    var ticketAssigment = new TicketAssigment
                    {
                        TicketId = ticket.Id,
                        UserId = request.UserAttendId,
                        State = true,
                        CreatedAt = DateTime.Now,
                        CreatedUser = userAssigned.Email
                    };
                    _context.TicketAssigments.Add(ticketAssigment);
                    await _context.SaveChangesAsync();
                }

                var Cat = await _context.Categories.FirstOrDefaultAsync(c => c.Id == request.SubCatId);

                //Mensaje para el usuario
                string cuerpoTxt = $@"
<html>
<body>
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px;'>
        <tr>
            <td >
              Se ha generado un nuevo ticket de soporte de forma manual, el cual ya fue resuelto.
            </td>
        </tr>
        <tr>
            <td >
              <b>ID del Ticket:</b> {ticket.Id}
            </td>
        </tr>
        <tr>
            <td >
              <b>Fecha y hora:</b> {DateTime.Now}
            </td>
        </tr>
    <tr>
            <td >
              <b>Solicitante:</b> {usuarioAtendido?.FirstName ?? ""} {usuarioAtendido?.LastName ?? ""}
            </td>
        </tr>
        <tr>
            <td >
              <b>Atendido por:</b> {userAssigned?.Email ?? ""}
            </td>
        </tr>
         <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
        <tr>
            <td >
              <u><b>Información del ticket</b></u>
            </td>
        </tr>
        <tr>
           <td>
            <b>Título:</b> {CapitalizeFirstLetter(request.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Descripción:</b> {CapitalizeFirstLetter(request.Description ?? "")}
            </td>
        </tr>
        <tr>
           <td>
            <b>Categoría:</b> {CapitalizeFirstLetter(Cat?.CategoryName ?? "")}
            </td>
        </tr>
 <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
        <tr>
           <td>
            Puedes ingresar al sistema en el siguiente enlace:
            </td>
        </tr>
        <tr>
           <td >
            <a href='{urlLink}/supportListAdm' style='color: #2980B9; text-decoration: none;'>Sistema de Soporte Pilarh</a>
            </td>
        </tr>
    </table>
 <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
{firmaHtml}
<br><br>
{mensajeConfidencialidad}
</body>
</html>";
                string cuerpoTxtUser = $@"
<html>
<body>
       <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px;'>
        <tr>
            <td >
              Le informamos que su ticket de soporte con el ID <b>{ticket?.Id}</b> ha sido marcado como resuelto. 
              Si desea revisar la solución o tiene comentarios adicionales, puede acceder al enlace a continuación para ingresar al sistema:
            </td>
        </tr>
        <tr>
           <td >
            <a href='{urlLink}/supportList' style='color: #2980B9; text-decoration: none;'>Sistema de Soporte Pilarh</a>
            </td>
        </tr>
        <tr>
           <td >
            Si no recibimos ninguna respuesta en las próximas 24 horas, el ticket se cerrará automáticamente.
           </td>
       </tr>
        <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
        <tr>
            <td >
              <b>Título:</b> {ticket?.Title ?? ""}
            </td>
        </tr>
        <tr>
            <td >
              <b>Descripción:</b> {ticket?.Description ?? ""}
            </td>
        </tr>
        <tr>
            <td >
              <b>Respuesta:</b> {request.UserResponse ?? ""}
            </td>
        </tr>
        <tr>
            <td >
              <b>Fecha y hora:</b> {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td >
              <b>Atendido por:</b> {userAssigned?.Email ?? ""}
            </td>
        </tr>
    </table>
<br><br>
<hr style='border: none; border-top: 1px solid #2C3E50;'>
<br><br>
{firmaHtml}
<br><br>
{mensajeConfidencialidad}
</body>
</html>";
                var sb = new StringBuilder();
                string subject = "Registro de soporte manual";
                string subjectUser = "Ticket resuelto";
                sb.AppendLine($"Se registro un nuevo ticket con ID {ticket?.Id}:");
                sb.AppendLine($"Descripción: {CapitalizeFirstLetter(request?.Description ?? "")}");
                sb.AppendLine($"Respuesta: ");
                sb.AppendLine($"{CapitalizeFirstLetter(request?.UserResponse ?? "")}");
                sb.AppendLine($"Fecha y hora: {DateTime.Now}");
                sb.AppendLine($"Atte. {request?.UserAttendEmail.ToLower()}");

                string smsMessage = sb.ToString();

                string codigoPais = "504";

                //find users administrators and operatives
                var users = (from u in _context.Users
                             join ur in _context.UserRoles on u.Id equals ur.UserId
                             join r in _context.Roles on ur.RoleId equals r.Id
                             where u.State == true && ur.State == true
                             && (r.RolName == "Administrador" || r.RolName == "Operativo")
                             //Filtro por roles a los usuarios que les tiene que llegar el correo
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
                            try
                            {
                                await SendEmailTM(request, item.Email, cuerpoTxt, subject);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Error al enviar correo a {Email}", item.Email);
                                throw;
                            }
                        });
                    }

                    if (!string.IsNullOrEmpty(usuarioAtendido?.Email))
                    {
                        try
                        {
                            await SendEmailTM(request, usuarioAtendido.Email, cuerpoTxtUser, subjectUser);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error al enviar correo a usuario atendido {Email}", usuarioAtendido.Email);
                            throw;
                        }
                    }

                    await transaction.CommitAsync();
                    // Respuesta exitosa
                    response.Message = "Se registró con éxito";
                    response.Code = 200;
                    _logger.LogInformation("Informativo - Método: {MethodName} - Se registró manualmente con éxito el ticket con id: {idTicket} - Procesa: {processedBy}", nameof(CreateManualTicket), ticket?.Id, request?.ProcessedBy);
                    return response;
                }
                else
                {
                    await transaction.RollbackAsync();
                    response.Message = "Error registrando el ticket";
                    response.Code = 400;
                    _logger.LogWarning("Método: {MethodName} - Error registrando manualmente el ticket para el usuario: {UserAssigned} , no se encontraron usuarios con rol administradores u operativos", nameof(CreateManualTicket), request?.UserAttendEmail);
                    return response;
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                response.Message = "Ocurrió un error durante el registro del ticket";
                response.Code = 500;
                _logger.LogError("Método: {MethodName} - Error registrando manualmente el ticket - Usuario: {userEmail} - Error: {exMessage}", nameof(CreateManualTicket), request.UserAttendEmail, ex.Message.ToString());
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
                               idCat = c.Id,
                               ParentCategory = c.Parent.CategoryName,
                               s.StatusName,
                               StatusId = s.Id,
                               b.BranchName,
                               cu.FirstName,
                               cu.LastName,
                               cu.UserName,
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
                               idCat = c.Id,
                               ParentCategory = c.Parent.CategoryName,
                               s.StatusName,
                               StatusId = s.Id,
                               s.Orden,
                               b.BranchName,
                               cu.FirstName,
                               cu.LastName,
                               cu.UserName,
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
        public async Task<IEnumerable<object>> GetTicketListFilter(string? filter)
        {
            try
            {
                var hasFilter = !string.IsNullOrWhiteSpace(filter);
                var f = hasFilter ? filter!.Trim() : null;

                var q = _context.Tickets
                    .AsNoTracking()
                    .Select(t => new
                    {
                        t.Id,
                        t.CreatedAt,
                        t.Title,
                        t.Description,
                        t.Category.CategoryName,
                        idCat = t.Category.Id,
                        ParentCategory = t.Category.Parent.CategoryName,
                        t.Status.StatusName,
                        StatusId = t.Status.Id,
                        t.Status.Orden,
                        t.CreatedUserNavigation.Branch.BranchName,
                        t.CreatedUserNavigation.FirstName,
                        t.CreatedUserNavigation.LastName,
                        t.CreatedUserNavigation.UserName,
                        t.CreatedUserNavigation.Email,
                        assignedUser = t.TicketAssigments
                                   .Select(a => a.User.Email)
                                   .Distinct()
                                   .ToList(),
                        Attachments = t.TicketAttachments
                               .Select(ta => new
                               {
                                   ta.Id,
                                   ta.FileName,
                                   ta.ContentType
                               })
                               .ToList()
                    });
                if (hasFilter)
                {
                    q = q.Where(x =>
                                    EF.Functions.Like(x.Title, $"%{f}%") ||
                EF.Functions.Like(x.Description, $"%{f}%") ||
                EF.Functions.Like(x.CategoryName, $"%{f}%") ||
                EF.Functions.Like(x.ParentCategory, $"%{f}%") ||
                EF.Functions.Like(x.StatusName, $"%{f}%") ||
                EF.Functions.Like(x.BranchName, $"%{f}%") ||
                EF.Functions.Like(x.FirstName, $"%{f}%") ||
                EF.Functions.Like(x.LastName, $"%{f}%") ||
                EF.Functions.Like(x.UserName, $"%{f}%") ||
                EF.Functions.Like(x.Email, $"%{f}%") ||
                x.assignedUser.Any(u => EF.Functions.Like(u, $"%{f}%"))
                    );
                }

                var result = await q
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(50)
                    .ToListAsync();

                return result;

            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo lista de tickets - Error: {exMessage}", nameof(GetTickestListAll), ex.Message.ToString());
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetUserListAdmin(int idCat)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                using (SqlConnection conexion = new(_context.Database.GetConnectionString()))
                {
                    await conexion.OpenAsync();
                    cmd.Connection = conexion;
                    var query = @"select u.id, u.email
from support.userFunctions uf
join support.functionCategories fc on uf.functionID = fc.functionID
join support.functions f on fc.functionID = f.id
--join support.categories c on fc.categoryID = c.id
join support.users u on uf.userID = u.id
join support.userRoles ur on ur.userID = u.id
join support.roles r on ur.roleID = r.id
where fc.categoryID = @idCat and r.rolName in('Administrador', 'Operativo') and ur.[state] = 1 and uf.[state] = 1 and fc.[state] = 1 and u.[state] = 1
group by u.id, u.email";
                    cmd.CommandText = (query);
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@idCat", idCat);

                    var userList = new List<GenericList>();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var users = new GenericList()
                                {
                                    Id = await reader.GetFieldValueAsync<int>(0),
                                    Name = await reader.GetFieldValueAsync<string>(1),
                                };
                                userList.Add(users);
                            }
                        }
                        return userList;
                    }
                }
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
                var attachmentTickets = await _context.TicketAttachments
                    .Where(t => t.TicketId == idTicket)
                    .Select(t => new
                    {
                        t.Id,
                        t.FileName,
                        t.ContentType
                    })
                    .ToListAsync();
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
                               AttachmentTickets = attachmentTickets,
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
        public async Task<ActionResult<object>> CloseDueTickets(string masterKeyH, int statusId)
        {
            var response = new CreateTicketResponseDto();
            if (masterKey != masterKeyH)
            {
                response.Code = 400;
                response.Message = "La credencial no coincide";
                return response;
            }
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var dueTickets = (from t in _context.Tickets
                                  join s in _context.Statuses on t.StatusId equals s.Id
                                  join th in _context.TicketStatusHistories on t.Id equals th.TicketId
                                  join u in _context.Users on t.CreatedUser equals u.Id
                                  join ta in _context.TicketAssigments on t.Id equals ta.TicketId
                                  join ua in _context.Users on ta.UserId equals ua.Id
                                  where s.StatusName == "Resuelto" && th.NewStatusId == t.StatusId
                                  && EF.Functions.DateDiffHour(th.ProcessedAt, DateTime.Now) >= 24
                                  select new
                                  {
                                      TicketId = t.Id,
                                      t.StatusId,
                                      LapsoHoras = EF.Functions.DateDiffHour(th.ProcessedAt, DateTime.Now),
                                      u.Email,
                                      assignedUser = ua.Email,
                                      t.Description,
                                      t.Title,
                                      t.CategoryId
                                  }).ToList();
                if (dueTickets.Count == 0)
                {
                    response.Message = "No hay tickets por cerrar";
                    response.Code = 200;
                    return response;
                }

                foreach (var dt in dueTickets)
                {
                    var cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px; width: 100%; max-width: 600px;'>
        <tr>
            <td>
              <u><b>Ticket Cerrado</b></u>
            </td>
        </tr>
        <tr>
            <td >
              Su ticket con ID <b>{dt.TicketId}</b> ha sido cerrado automáticamente.
            </td>
        </tr>
        <tr><td><hr style='border: none; border-top: 1px solid #2C3E50;'></td></tr>  
        <tr>
            <td >
              <b>Respuesta:</b> Su ticket ha sido cerrado automáticamente.
            </td>
        </tr>
        <tr>
            <td >
              <b>Fecha y hora de cierre:</b> {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td  >
              <b>Atendido por:</b> {dt.assignedUser}
            </td>
        </tr>
        <tr><td><hr style='border: none; border-top: 1px solid #2C3E50;'></td></tr>
        <tr>
            <td>
              <u><b>Información del ticket.</b></u>
            </td>
        </tr>
        <tr>
           <td >
            <b>Categoría:</b> {CapitalizeFirstLetter(dt.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td >
            <b>Descripción:</b> {CapitalizeFirstLetter(dt.Description ?? "")}
            </td>
        </tr>

    </table>
    <br><br>
    <hr style='border: none; border-top: 1px solid #2C3E50;'>
    <br><br>
{firmaHtml}
<br>
{mensajeConfidencialidad}
</body>
</html>";
                    var cuerpoTxtAdm = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px; width: 100%; max-width: 600px;'>
        <tr>
            <td>
              <u><b>Ticket Cerrado</b></u>
            </td>
        </tr>
        <tr>
            <td >
              El ticket con ID <b>{dt.TicketId}</b> ha sido cerrado automáticamente.
            </td>
        </tr>
        <tr>
           <td >
            <b>Ingresado por:</b> {dt.Email}
            </td>
        </tr>
        <tr><td><hr style='border: none; border-top: 1px solid #2C3E50;'></td></tr>  
        <tr>
            <td >
              <b>Fecha y hora de cierre:</b> {DateTime.Now}
            </td>
        </tr>
        <tr>
            <td>
              <b>Atendido por:</b> {dt.assignedUser}
            </td>
        </tr>
        <tr><td><hr style='border: none; border-top: 1px solid #2C3E50;'></td></tr>
        <tr>
            <td>
              <u><b>Información del ticket.</b></u>
            </td>
        </tr>
        <tr>
           <td >
            <b>Categoría:</b> {CapitalizeFirstLetter(dt.Title ?? "")}
            </td>
        </tr>
        <tr>
           <td >
            <b>Descripción:</b> {CapitalizeFirstLetter(dt.Description ?? "")}
            </td>
        </tr>
    </table>
    <br><br>
    <hr style='border: none; border-top: 1px solid #2C3E50;'>
    <br><br>
{firmaHtml}
<br>
{mensajeConfidencialidad}
</body>
</html>";

                    var statusHistory = new TicketStatusHistory
                    {
                        TicketId = dt.TicketId,
                        Coment = "Ticket cerrado automáticamente",
                        PreviousStatusId = dt.StatusId,
                        NewStatusId = statusId,
                        ProcessedAt = DateTime.Now,
                        ProcessedBy = dt.assignedUser
                    };
                    _context.TicketStatusHistories.Add(statusHistory);

                    //lo siguiente es modificar el estado del ticket
                    var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == dt.TicketId);
                    if (ticket != null)
                    {
                        //Actualizar al nuevo estado
                        ticket.StatusId = statusId;
                        ticket.UpdatedAt = DateTime.Now;
                        _context.Tickets.Update(ticket);
                    }

                    await _context.SaveChangesAsync();

                    //find users assigned to the functions category
                    var users = (from fc in _context.FunctionCategories
                                 join uf in _context.UserFunctions on fc.FunctionId equals uf.FunctionId
                                 join u in _context.Users on uf.UserId equals u.Id
                                 join ur in _context.UserRoles on u.Id equals ur.UserId
                                 join r in _context.Roles on ur.RoleId equals r.Id
                                 where fc.CategoryId == dt.CategoryId
                                 && uf.State == true
                                 && fc.State == true
                                 && u.State == true
                                 && (r.RolName.ToLower() == "administrador" || r.RolName.ToLower() == "operativo") //Filtro por roles a los usuarios que les tiene que llegar el correo si su cargo esta relacionado con la categoria
                                 select new
                                 {
                                     u.Email,
                                     u.CellPhone
                                 }).ToList();
                    var uniqueContacts = users
              .Select(u => new { u.Email, u.CellPhone })
              .Distinct()
              .ToList();

                    _taskQueue.EnqueueTask(async token =>
                    {
                        // Enviar correo electrónico al usuario
                        await SendEmailNormal(dt.Email, cuerpoTxt, "Ticket cerrado");
                    });
                    if (uniqueContacts.Count > 0)
                    {
                        foreach (var item in uniqueContacts)
                        {
                            // enviar correo a los usuarios administradores asignados
                            _taskQueue.EnqueueTask(async token =>
                            {
                                await SendEmailNormal(item.Email, cuerpoTxtAdm, "Ticket cerrado");
                            });
                        }
                    }
                }
                await transaction.CommitAsync();
                response.Message = "Proceso completo";
                response.Code = 200;
                return response;

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                response.Message = "Ocurrió un error durante el proceso de cierre de tickets";
                response.Code = 500;
                _logger.LogError("Método: {MethodName} - Error invocando el proceso de cierre de tickets -  Error: {exMessage}", nameof(CloseDueTickets), ex.Message.ToString());
                return response;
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
        private async Task SendEmailAList(DtoTicket request, string email, string cuerpoTxt, string subject, List<ContactList> contactLists)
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
                await _emailService.SendEmailAList(dtoEmail, contactLists);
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
                _logger.LogError("Método: {MethodName} - Error enviando mensaje de texto al número: {numero} - Error: {exMessage}", nameof(SendSms), cellPhone, ex.Message.ToString());
                throw;
            }

        }
        public static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }
        private async Task<TicketStatusHistory> AddTicketStatusHistory(int ticketId, string coment, string? comentSolution, int statusId, int? prevStatusId, string processedBy)
        {
            var ticketHistory = new TicketStatusHistory
            {
                TicketId = ticketId,
                Coment = coment,
                ComentSolution = comentSolution,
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
