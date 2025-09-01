using AkFacturacionAPI.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AkFacturacionAPI.DTOs;

namespace AkFacturacionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegimenFiscalManagementController : ControllerBase
    {
        private readonly IRegimenFiscalManagement _regimenFiscalManagement;

        public RegimenFiscalManagementController(IRegimenFiscalManagement regimenFiscalManagement)
        {
            _regimenFiscalManagement = regimenFiscalManagement;
        }
        
        [Authorize]
        [HttpPost("create-regimen-fiscal")]
        public async Task<IActionResult> CreateRegimenFiscal([FromBody]RegimenFiscalUpdateOrCreateDTO regimenFiscalDTO)
        {
            var response = await _regimenFiscalManagement.CreateRegimenFiscal(regimenFiscalDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpGet("get-regimen-fiscal")]
        public async Task<IActionResult> GetRegimenFiscal([FromQuery] int status)
        {
            var response = await _regimenFiscalManagement.GetRegimenFiscal(status);
            if (!response.Success)
            {
                return BadRequest(response.Message); 
            }
            return Ok(response.RegimenFiscal);
        }
        
        [Authorize]
        [HttpPut("update-regimen-fiscal/{id}")]
        public async Task<IActionResult> UpdateRegimenFiscal(int id, [FromBody] RegimenFiscalUpdateOrCreateDTO regimenFiscalDTO)
        {
            var response = await _regimenFiscalManagement.UpdateRegimenFiscal(id, regimenFiscalDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpPut("activate-deactivate-regimen-fiscal/{id}")]
        public async Task<IActionResult> StatusRegimenFiscal(int id, [FromQuery] int status)
        {
            var response = await _regimenFiscalManagement.StatusRegimenFiscal(id, status);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response.Message);
        }
    }
}