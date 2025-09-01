using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturaController : ControllerBase
    {
        private readonly IFacturaService _facturaService;

        public FacturaController(IFacturaService facturaService)
        {
            _facturaService = facturaService;
        }

        [Authorize]
        [HttpPost("timbrar")]
        public async Task<IActionResult> TimbrarFactura([FromBody] TimbradoSolicitudDTO solicitud)
        {
            if (solicitud == null)
            {
                return BadRequest(new GeneralResponse(false, "La solicitud no puede ser nula."));
            }

            var respuesta = await _facturaService.TimbrarFacturaAsync(solicitud);
            if (!respuesta.Success)
            {
                return BadRequest(respuesta);
            }

            return Ok(respuesta);
        }

        
        [Authorize]
        [HttpPost("timbrar-complemento-pago")]
        public async Task<IActionResult> TimbrarComplementoPago([FromBody] PagoComplementoSolicitudDTO solicitud)
        {
            if (solicitud == null)
            {
                return BadRequest(new { message = "La solicitud no puede ser nula." });
            }

            try
            {
                var respuesta = await _facturaService.TimbrarComplementoPagoAsync(solicitud);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        
        [Authorize]
        [HttpDelete("cancelar/{cfdiId}")]
        public async Task<IActionResult> CancelarCfdi(string cfdiId, [FromQuery] string type, [FromQuery] string motive, [FromQuery] string? uuidReplacement = null)
        {
            var respuesta = await _facturaService.CancelarCfdiAsync(cfdiId, type, motive, uuidReplacement);
            if (!respuesta.Success)
            {
                return BadRequest(respuesta);
            }

            return Ok(respuesta);
        }


        [Authorize]
        [HttpGet("obtener-cfdis")]
        public async Task<IActionResult> ObtenerCfdis([FromQuery] string type, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] string? receptorRfc)
        {
            var respuesta = await _facturaService.ObtenerCfdisAsync(type, startDate, endDate, receptorRfc);

            if (!respuesta.Success)
            {
                return BadRequest(new ServiceResponses.GeneralResponse(false, respuesta.Message));
            }

            return Ok(respuesta);
        }

    }

}