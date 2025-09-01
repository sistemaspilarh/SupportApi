using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SupportApi.Models.DTO;
using SupportApi.Services.ServicesProcess.ActivosFijos;

namespace SupportApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ActivosFijosController(IActivosFijos serviceActivosFijos) : ControllerBase
    {
        private readonly IActivosFijos _serviceActivosFijos = serviceActivosFijos;

        [HttpGet("ObtenerOficinas")]
        public async Task<IActionResult> ObtenerOficinas()
        {
            try
            {
                var list = await _serviceActivosFijos.ObtenerOficinas();
                return Ok(list); 
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex?.InnerException?.Message.ToString(),
                    code = 400
                };
                return BadRequest(errorResponse);
            }
        }

        [HttpGet("ObtenerActivoByCode/{code}")]
        public async Task<ActionResult> ObtenerActivoByCode(string code)
        {
            try
            {
                var lista = await _serviceActivosFijos.ObtenerActivoByCode(code);
                return Ok(lista);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return BadRequest(errorResponse);
            }
        }
        [HttpGet("ObtenerControlActivosByEstado/{estado}")]
        public async Task<ActionResult> ObtenerControlActivosByEstado(int estado)
        {
            try
            {
                var lista = await _serviceActivosFijos.ObtenerControlActivosByEstado(estado);
                return Ok(lista);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return BadRequest(errorResponse);
            }
        }

        [HttpPost("GuardarControlActivo")]
        public async Task<ActionResult<object>> GuardarControlActivo([FromBody] DtoActivoControl request)
        {
            try
            {
                var result = await _serviceActivosFijos.GuardarControlActivo(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex?.InnerException?.Message.ToString(),
                    code = 400
                };
                return BadRequest(errorResponse);
            }
        }

        [HttpPut("ActualizaControlActivo")]
        public async Task<ActionResult<object>> ActualizaControlActivo([FromBody] DtoActivoControl request)
        {
            try
            {
                var result = await _serviceActivosFijos.ActualizaControlActivo(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex?.InnerException?.Message.ToString(),
                    code = 400
                };
                return BadRequest(errorResponse);
            }
        }
        [HttpPut("ActualizaEstadoControlActivo/{controlId}/{estado}")]
        public async Task<ActionResult<object>> ActualizaEstadoControlActivo(int controlId, int estado)
        {
            try
            {
                return await _serviceActivosFijos.ActualizaEstadoControlActivo(controlId, estado);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return BadRequest(errorResponse);
            }
        }
        [HttpPost("GuardarControlActivoDetalle")]
        public async Task<ActionResult<object>> GuardarControlActivoDetalle([FromBody] DtoActivoControlDetalle request)
        {
            try
            {
                return await _serviceActivosFijos.GuardarControlActivoDetalle(request);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return BadRequest(errorResponse);
            }
        }

        [HttpPut("ActualizaControlActivoDetalle")]
        public async Task<ActionResult<object>> ActualizaControlActivoDetalle([FromBody] DtoActivoControlDetalle request)
        {
            try
            {
                return await _serviceActivosFijos.ActualizaControlActivoDetalle(request);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return BadRequest(errorResponse);
            }
        }
        [HttpDelete("EliminaControlActivoDetalle/{activoDetalleId}")]
        public async Task<ActionResult<object>> EliminaControlActivoDetalle(int activoDetalleId)
        {
            try
            {
                return await _serviceActivosFijos.EliminaControlActivoDetalle(activoDetalleId);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Error: " + ex?.InnerException?.Message.ToString(),
                    code = 400
                };
                return BadRequest(errorResponse);
            }
        }

    }
}
