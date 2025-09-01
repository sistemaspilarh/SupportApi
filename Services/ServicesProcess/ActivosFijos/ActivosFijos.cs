using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SupportApi.Models.ActivosFijos;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.ActivosFijos
{
    public class ActivosFijos : IActivosFijos
    {
        private readonly ActivosFijosContext _context;
        private readonly ILogger<ActivosFijos> _logger;

        public ActivosFijos(ActivosFijosContext context, ILogger<ActivosFijos> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<IEnumerable<dynamic>> ObtenerOficinas()
        {
            try
            {
                var query = _context.Oficinas.AsQueryable().Where(o => o.Estaactiva == true);
                var list = await query
                    .Select(o => new DtoOficina
                    {
                        SecuencialOficina = o.Secuencialdivision,
                        Oficina = o.SecuencialdivisionNavigation.Nombre
                    }).OrderBy(o => o.Oficina)
                    .ToListAsync();
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo las oficinas. Error: {exMessage}", nameof(ObtenerOficinas), ex.InnerException?.ToString());
                throw;
            }
        }
        public async Task<ActionResult<dynamic>> GuardarControlActivo(DtoActivoControl request)
        {
            var response = new ResponseDto();
            var controlActivo = await _context.Controls.FirstOrDefaultAsync(c => c.Fecha == request.Fecha & c.Secuencialoficina == request.SecuencialOficina);
            if (controlActivo != null)
            {
                response.Message = "El registro con fecha y oficina ya esta ingresado en el sistema.";
                response.Code = 400;

                return response;
            }
            try
            {
                var control = new Control
                {
                    Fecha = request.Fecha,
                    Descripcion = request.Descripcion,
                    Estado = request.Estado,
                    Secuencialoficina = request.SecuencialOficina,
                    Fechacliente = DateTime.Now,
                    Codigousuario = request.CodigoUsuario,
                    Activo = request.Activo,
                };
                _context.Controls.Add(control);
                await _context.SaveChangesAsync();
                response.Message = "Se registró con éxito";
                response.Code = 200;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error guardando el registro. Error: {exMessage}", nameof(GuardarControlActivo), ex.InnerException?.ToString());
                throw;
            }
        }
        public async Task<ActionResult<dynamic>> ActualizaControlActivo(DtoActivoControl request)
        {
            var response = new ResponseDto();
            var controlActivo = await _context.Controls.FirstOrDefaultAsync(c => c.Fecha == request.Fecha & c.Secuencialoficina == request.SecuencialOficina & c.Id != request.Id);
            if (controlActivo != null)
            {
                response.Message = "El registro con la misma fecha y oficina ya esta ingresado en el sistema.";
                response.Code = 400;

                return response;
            }
            try
            {
                var control = await _context.Controls.FindAsync(request.Id);
                if (control != null)
                {
                    control.Fecha = request.Fecha;
                    control.Descripcion = request.Descripcion;
                    control.Estado = request.Estado;
                    control.Secuencialoficina = request.SecuencialOficina;
                    control.Codigousuario = request.CodigoUsuario;
                    await _context.SaveChangesAsync();
                }
                else
                {
                    response.Message = "No se encuentra el control de activo";
                    response.Code = 400;
                    return response;
                }

                response.Message = "Se modificó con éxito";
                response.Code = 200;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error actualizando el registro. Error: {exMessage}", nameof(ActualizaControlActivo), ex.InnerException?.ToString());
                throw;
            }
        }
        public async Task<ActionResult<dynamic>> ActualizaEstadoControlActivo(int controlId, int estado)
        {
            var response = new ResponseDto();
            try
            {
                var control = await _context.Controls.FindAsync(controlId);
                if (control != null)
                {
                    control.Estado = estado;
                    await _context.SaveChangesAsync();
                }
                response.Message = "Se modificó con éxito";
                response.Code = 200;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error actualizando el registro. Error: {exMessage}", nameof(ActualizaEstadoControlActivo), ex.InnerException?.ToString());
                throw;
            }
        }
        public async Task<ActionResult<dynamic>> GuardarControlActivoDetalle(DtoActivoControlDetalle request)
        {
            var response = new ResponseDto();
            var controlActivoDetalle = await _context.Controldetalles.FirstOrDefaultAsync(c => c.Idcontrol == request.IdControl & c.Secuencialactivo == request.SecuencialActivo);
            if (controlActivoDetalle != null)
            {
                response.Message = "El registro ya esta en el control seleccionado.";
                response.Code = 400;

                return response;
            }
            try
            {
                var controlDetalle = new Controldetalle
                {
                    Idcontrol = request.IdControl,
                    Secuencialactivo = request.SecuencialActivo,
                    Descripcion = request.Descripcion,
                    Codigousuario = request.CodigoUsuario,
                    Activo = request.Activo,
                    Fechacliente = DateTime.Now,
                };
                _context.Controldetalles.Add(controlDetalle);
                await _context.SaveChangesAsync();
                response.Message = "Se registró con éxito";
                response.Code = 200;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error guardando el registro. Error: {exMessage}", nameof(GuardarControlActivoDetalle), ex.InnerException?.ToString());
                throw;
            }
        }
        public async Task<ActionResult<dynamic>> ActualizaControlActivoDetalle(DtoActivoControlDetalle request)
        {
            var response = new ResponseDto();
            try
            {
                var controlDetalle = await _context.Controldetalles.FindAsync(request.Id);
                if (controlDetalle != null)
                {
                    controlDetalle.Descripcion = request.Descripcion;
                    await _context.SaveChangesAsync();
                }
                response.Message = "Se modificó con éxito";
                response.Code = 200;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error actualizando el registro. Error: {exMessage}", nameof(ActualizaControlActivoDetalle), ex.InnerException?.ToString());
                throw;
            }
        }

        public async Task<ActionResult<object>> EliminaControlActivoDetalle(int activoDetalleId)
        {
            var response = new ResponseDto();
            try
            {
                var controlDetalle = await _context.Controldetalles.FindAsync(activoDetalleId);

                _context.Controldetalles.Remove(controlDetalle);
                await _context.SaveChangesAsync();
                response.Message = "Se eliminó con éxito";
                response.Code = 200;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error eliminando el registro. Error: {exMessage}", nameof(EliminaControlActivoDetalle), ex.InnerException?.ToString());
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> ObtenerActivoByCode(string code)
        {
            try
            {
                var query = _context.Activos.AsQueryable();
                var list = await query.Select(a => new
                {
                    a.Secuencial,
                    a.Costo,
                    a.Descripcion,
                    a.Codigocompuesto
                }).Where(c => c.Codigocompuesto == code).ToListAsync();
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo el activo. Error: {exMessage}", nameof(ObtenerActivoByCode), ex.InnerException?.ToString());
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> ObtenerControlActivosByEstado(int estado)
        {
            var response = new ResponseDto();
            try
            {
                var query = _context.Controls.Include(c => c.SecuencialoficinaNavigation).AsQueryable();
                query = query.Where(c => c.Estado == estado);
                var list = await query
                    .OrderByDescending(c => c.Fecha)
                    .Take(20)
                        .Select(c => new
                        {
                            c.Id,
                            c.Fecha,
                            c.Descripcion,
                            c.Estado,
                            c.Secuencialoficina,
                            c.Fechacliente,
                            c.Codigousuario,
                            c.Activo,
                            OficinaNombre = c.SecuencialoficinaNavigation.Ciudad
                        })
                    .ToListAsync();
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo el control de activo. Error: {exMessage}", nameof(ObtenerControlActivosByEstado), ex.InnerException?.ToString());
                throw;
            }
        }
    }
}
