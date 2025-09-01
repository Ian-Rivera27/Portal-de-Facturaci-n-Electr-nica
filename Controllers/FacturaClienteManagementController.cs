using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AkFacturacionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturaClienteManagementController : ControllerBase
    {
        private readonly IFacturaClienteManagement _facturaClienteManagement;
        
        public FacturaClienteManagementController(IFacturaClienteManagement facturaClienteManagement)
        {
            _facturaClienteManagement = facturaClienteManagement;
        }
        
        [Authorize]
        [HttpPost("create-factura")]
        public async Task<IActionResult> CreateFacturaCliente([FromForm] FacturaClienteCreateDTO request)
        {
            var response = await _facturaClienteManagement.CreateFacturaCliente(request);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpGet("get-facturas")]
        public async Task<IActionResult> GetFacturasCliente([FromQuery] FacturaClienteRequestDTO request)
        {
            var response = await _facturaClienteManagement.GetFacturasCliente(request);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Facturas);
        }
        
        [Authorize]
        [HttpPut("cambiar-pago-factura/{idFactura}")]
        public async Task<IActionResult> CambiarPagoFactura(int idFactura, [FromQuery] int pagada)
        {
            var response = await _facturaClienteManagement.CambiarPagoFactura(idFactura, pagada);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpPut("change-status/{idFactura}")]
        public async Task<IActionResult> StatusFactura(int idFactura, [FromQuery] int status)
        {
            var response = await _facturaClienteManagement.StatusFactura(idFactura, status);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpPost("create-pago-parcial")]
        public async Task<IActionResult> CreatePagoParcial([FromForm] FacturaPagoCreateDTO request)
        {
            var response = await _facturaClienteManagement.CreatePagoParcial(request);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpPut("desactivar-pago-parcial")]
        public async Task<IActionResult> StatusPagoParcial([FromQuery] int idPago)
        {
            var response = await _facturaClienteManagement.StatusPagoParcial(idPago);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }

        [Authorize]
        [HttpGet("get-pagos-parciales")]
        public async Task<IActionResult> GetPagosParcialesByFactura([FromQuery] int idFactura)
        {
            var response = await _facturaClienteManagement.GetPagosParcialesByFactura(idFactura);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Pagos);
        }
    }
}

