using AkFacturacionAPI.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AkFacturacionAPI.DTOs;

namespace AkFacturacionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsosCFDiManagementController : ControllerBase
    {
        private readonly IUsosCFDiManagement _usosCFDiManagement;

        public UsosCFDiManagementController(IUsosCFDiManagement usosCFDiManagement)
        {
            _usosCFDiManagement = usosCFDiManagement;
        }
        
        [Authorize]
        [HttpPost("create-uso-cfdi")]
        public async Task<IActionResult> CreateUsosCFDi([FromBody]UsoCDFiCreateorUpdateDTO usoCFDiDTO)
        {
            var response = await _usosCFDiManagement.CreateUsosCFDi(usoCFDiDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpGet("get-usos-cfdi")]
        public async Task<IActionResult> GetUsosCFDi([FromQuery] int status)
        {
            var response = await _usosCFDiManagement.GetUsosCFDi(status);
            if (!response.Success)
            {
                return BadRequest(response.Message); 
            }
            return Ok(response.UsosCFDi);
        }
        
        [Authorize]
        [HttpPut("update-cliente/{id}")]
        public async Task<IActionResult> UpdateUsoCFDI(int id, [FromBody] UsoCDFiCreateorUpdateDTO usoCFDiDTO)
        {
            var response = await _usosCFDiManagement.UpdateUsoCFDI(id, usoCFDiDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpPut("activate-deactivate-usos-cfdi/{id}")]
        public async Task<IActionResult> StatusUsoCFDi(int id, [FromQuery] int status)
        {
            var response = await _usosCFDiManagement.StatusUsoCFDi(id, status);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response.Message);
        }
    }
}