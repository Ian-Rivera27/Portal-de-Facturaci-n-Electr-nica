using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Filters;

namespace AkFacturacionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogoSATManagementController : ControllerBase
    {
        private readonly ICatalogoSATManagement _catalogoSatManagement;

        public CatalogoSATManagementController(ICatalogoSATManagement catalogoSatManagement)
        {
            _catalogoSatManagement = catalogoSatManagement;
        }

        
        [Authorize]
        [HttpPost("create-catalogo")]
        public async Task<IActionResult> CreateCatalogoSAT([FromBody] CatalogoSATDTOCreateOrUpdateDTO catalogoSat)
        {
            var response = await _catalogoSatManagement.CreateCatalogoSAT(catalogoSat);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpPost("create-regimen-fiscal-uso-cfdi")]
        public async Task<IActionResult> CreateRegimenFiscalUsoCFDI([FromBody] RegimenFiscalUsoCFDiCreateOrUpdateDTO regimenFiscalUsoCFDiDTO)
        {
            var response = await _catalogoSatManagement.CreateRegimenFiscalUsoCFDI(regimenFiscalUsoCFDiDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpGet("get-catalogos")]
        public async Task<IActionResult> GetCatalogoSAT([FromQuery] int status)
        {
            var response = await _catalogoSatManagement.GetCatalogoSAT(status);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Catalogo);
        }
        
        [Authorize]
        [HttpGet("get-regimen-fiscal-uso.cfdi")]
        public async Task<IActionResult> GetRegimenesFiscalesConUsosCFDI([FromQuery] int status)
        {
            var response = await _catalogoSatManagement.GetRegimenesFiscalesConUsosCFDI(status);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.RegimenFiscalUsoCFDi);
        }

        
        [Authorize]
        [HttpPut("update-regimen-fiscal-uso-cfdi/{id}")]
        public async Task<IActionResult>  UpdateRegimenesFiscalesConUsosCFDI(int id, [FromBody] RegimenFiscalUsoCFDiCreateOrUpdateDTO regimenFiscalUsoCfDiDTO)
        {
            var response = await _catalogoSatManagement.UpdateRegimenesFiscalesConUsosCFDI(id, regimenFiscalUsoCfDiDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpPut("update-catalogo/{id}")]
        public async Task<IActionResult> UpdateCatalogo(int id, [FromBody] CatalogoSATDTOCreateOrUpdateDTO catalogoSat)
        {
            var response = await _catalogoSatManagement.UpdateCatalogo(id, catalogoSat);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        
        [Authorize]
        [HttpPut("change-regimen-fiscal-uso-cfdi/{id}")]
        public async Task<IActionResult> StatusRegimenesFiscalesConUsosCFDI(int id, [FromQuery] int status)
        {
            var response = await _catalogoSatManagement.StatusRegimenesFiscalesConUsosCFDI(id, status);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpPut("change-status/{id}")]
        public async Task<IActionResult> StatusCatalogo(int id, [FromQuery] int status)
        {
            var response = await _catalogoSatManagement.StatusCatalogo(id, status);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
    }
}