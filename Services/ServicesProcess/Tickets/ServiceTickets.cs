using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportApi.Models;
using SupportApi.Models.DTO;
using SupportApi.Services.EmailService;
using SupportApi.Services.SmsService;
using SupportApi.Services.ProcessQueue;
using System.Text;
using System.Security.Cryptography.X509Certificates;

namespace SupportApi.Services.ServicesProcess.Tickets
{
    public class ServiceTickets(SupportPilarhContext context, IEmailService emailService, ISmsService smsService, IBackgroundProcess taskQueue) : IServiceTickets
    {
        private readonly SupportPilarhContext _context = context;
        private readonly IEmailService _emailService = emailService;
        private readonly ISmsService _smsService = smsService;
        private readonly IBackgroundProcess _taskQueue = taskQueue;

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
                    Title = request.Title,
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
                    jsonReturn = new { message = "Se registró con éxito", code = 200 };
                    return jsonReturn;
                }
                else
                {
                    await transaction.RollbackAsync();
                    jsonReturn = new
                    {
                        message = "Error: " + "No existe personal asignado para esta categoria. Comuniquese con el área encargada.",
                        code = 400
                    };
                    return jsonReturn;
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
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
                if(request?.StatusId == 4)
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


                jsonReturn = new { message = "Se registró con éxito", code = 200 };
                return jsonReturn;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                jsonReturn = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return jsonReturn;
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
                Console.WriteLine(ex.Message);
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
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<TicketAttachments> GetFileById(int id)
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
        public async Task<TicketAttachments> GetFileMsgById(int id)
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
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        private async Task SendEmail(DtoTicket request, string email, string cuerpoTxt, string subject)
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
        private async Task SendEmailAttachments(ProcessTicket request, string email, string cuerpoTxt, string subject)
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
        private async Task SendEmailNormal(string email, string cuerpoTxt, string subject)
        {
            var dtoEmail = new DtoEmail
            {
                To = email,
                Subject = subject,
                Body = cuerpoTxt,
            };
            await _emailService.SendEmail(dtoEmail);
        }
        private async Task SendSms(string cellPhone, string smsMessage)
        {
            var dtoSms = new DtoSms
            {
                Misdn = cellPhone,
                Message = smsMessage,
            };
            await _smsService.SendMessage(dtoSms);
        }
        public static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }
    }
}
