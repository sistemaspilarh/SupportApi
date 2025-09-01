using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.ActivosFijos
{
    public interface IActivosFijos
    {
        Task<IEnumerable<dynamic>> ObtenerOficinas();
        Task<ActionResult<dynamic>> GuardarControlActivo(DtoActivoControl request);
        Task<ActionResult<dynamic>> ActualizaControlActivo(DtoActivoControl request);
        Task<ActionResult<dynamic>> ActualizaEstadoControlActivo(int controlId, int estado);
        Task<ActionResult<dynamic>> GuardarControlActivoDetalle(DtoActivoControlDetalle request);
        Task<ActionResult<dynamic>> ActualizaControlActivoDetalle(DtoActivoControlDetalle request);
        Task<ActionResult<object>> EliminaControlActivoDetalle(int activoDetalleId);
        Task<IEnumerable<dynamic>> ObtenerActivoByCode(string code);
        Task<IEnumerable<dynamic>> ObtenerControlActivosByEstado(int estado);
    }
}
