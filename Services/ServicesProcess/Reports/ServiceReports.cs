using Microsoft.EntityFrameworkCore;
using SupportApi.Models;
using SupportApi.Services.ServicesProcess.Tickets;

namespace SupportApi.Services.ServicesProcess.Reports
{
    public class ServiceReports(SupportPilarhContext context, ILogger<ServiceTickets> logger) : IServiceReports
    {
        private readonly SupportPilarhContext _context = context;
        private readonly ILogger<ServiceTickets> _logger = logger;


        public async Task<IEnumerable<dynamic>> GetTicketsByState()
        {
            try
            {
                var result = await _context.Tickets
                      .GroupBy(t => new
                      {
                          t.Category.CategoryName,
                          ParentCategoryName = t.Category.Parent != null ? t.Category.Parent.CategoryName : null
                      })
                      .Select(g => new
                      {
                          g.Key.CategoryName,
                          g.Key.ParentCategoryName,
                          Total = g.Count()
                      })
                      .ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo lista de tickets - Error: {exMessage}", nameof(GetTicketsByState), ex.Message.ToString());
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetTicketTimeResolution()
        {
            try
            {
                var ticketData = await _context.Tickets
                    .Join(_context.TicketStatusHistories,
                        ticket => ticket.Id,
                        history => history.TicketId,
                        (ticket, history) => new { ticket, history })
                    .Where(history => history.history.NewStatusId == 3)
                    .ToListAsync(); // Traer los datos a memoria

                // Paso 2: Calcular el tiempo de resolución
                var result = ticketData
                    .GroupBy(g =>
                    {
                        // Calcular la diferencia en minutos
                        var timeDifference = (g.history.ProcessedAt - g.ticket.CreatedAt).TotalMinutes;

                        return timeDifference < 60 ? "Menos de 1 hora" :
                               timeDifference < 180 ? "1-3 horas" :
                               timeDifference < 480 ? "3-8 horas" :
                               "Más de 8 horas";
                    })
                    .Select(g => new
                    {
                        tiempoResolucion = g.Key,
                        total = g.Count()
                    })
                    .OrderBy(x => x.tiempoResolucion)
                    .ToList();

                return result;
            }
            catch (Exception ex)
            {

                _logger.LogError("Método: {MethodName} - Error obteniendo lista de tiempo de resolución de tickets - Error: {exMessage}", nameof(GetTicketTimeResolution), ex.Message.ToString());
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetTRDetails(string param = "")
        {
            try
            {
                var ticketData = await _context.Tickets
                    .Join(_context.TicketStatusHistories,
                        ticket => ticket.Id,
                        history => history.TicketId,
                        (ticket, history) => new { ticket, history })
                    .Join(_context.TicketAssigments,
                        ticketWithHistory => ticketWithHistory.ticket.Id,
                        assignment => assignment.TicketId,
                        (ticketWithHistory, assignment) => new { ticketWithHistory.ticket, ticketWithHistory.history, assignment })
                    .Join(_context.Users,
                        ticketWithAssignment => ticketWithAssignment.assignment.UserId,
                        user => user.Id,
                        (ticketWithAssignment, user) => new { ticketWithAssignment.ticket, ticketWithAssignment.history, ticketWithAssignment.assignment, user })
                    .Where(ticketWithUser => ticketWithUser.history.NewStatusId == 3)
                    .ToListAsync();

                // Paso 2: Filtrar los tickets en función del rango de tiempo proporcionado
                var filteredTickets = ticketData
                    .Where(g =>
                    {
                        // Calcular la diferencia en minutos
                        var timeDifference = (g.history.ProcessedAt - g.ticket.CreatedAt).TotalMinutes;

                        // Verificar el parámetro y filtrar según el rango de tiempo
                        return param == "Menos de 1 hora" && timeDifference < 60 ||
                               param == "1-3 horas" && timeDifference >= 60 && timeDifference < 180 ||
                               param == "3-8 horas" && timeDifference >= 180 && timeDifference <= 480 ||
                               param == "Más de 8 horas" && timeDifference > 480;
                    })
                    .Select(g => new
                    {
                        g.ticket.Id,
                        g.ticket.Title,
                        g.ticket.Description,
                        g.user.Email,
                        g.ticket.CreatedAt,
                        g.history.ProcessedAt,
                        tiempoResolucion = (g.history.ProcessedAt - g.ticket.CreatedAt).TotalMinutes // Puedes devolver el tiempo exacto si es necesario
                    })
                    .ToList();

                // Devolver los tickets filtrados
                return filteredTickets;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo el detalle de tickets para el parametro {param} - Error: {exMessage}", nameof(GetTRDetails), param, ex.Message.ToString());
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetTicketCatByUser(int userId = 0)
        {
            try
            {
                var data = from t in context.Tickets
                            join cat in context.Categories on t.CategoryId equals cat.Id
                            join parentCat in context.Categories on cat.ParentId equals parentCat.Id
                            where t.CreatedUser == userId
                            group new { parentCat, cat } by new { cat = parentCat.CategoryName, subCat = cat.CategoryName } into grouped
                            select new
                            {
                                Categoria = grouped.Key.cat,
                                SubCategoria = grouped.Key.subCat,
                                Total = grouped.Count()
                            };

                var result = await data.ToListAsync();
                return result;
            }
            catch (Exception ex)
            {

                _logger.LogError("Método: {MethodName} - Error obteniendo lista de ticket por categoria y usuario - Error: {exMessage}", nameof(GetTicketCatByUser), ex.Message.ToString());
                throw;
            }
        }

    }
}
