using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace AkFacturacionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProspectoManagementController : ControllerBase
    {
        private readonly IProspectoManagement _prospectoManagement;

        public ProspectoManagementController(IProspectoManagement prospectoManagement)
        {
            _prospectoManagement = prospectoManagement;
        }

        [Authorize]
        [Permission("Prospectos")]
        [HttpGet("get-prospectos")]
        public async Task<IActionResult> GetProspectos([FromQuery] int status)
        {
            var response = await _prospectoManagement.GetProspectos(status);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Prospectos);
        }
        
        [Authorize]
        [Permission("Prospectos",true)]
        [HttpPost("create-prospecto")]
        public async Task<IActionResult> CreateProspecto([FromBody] ProspectoCreateOrUpdateDTO prospectoDTO)
        {
            var response = await _prospectoManagement.CreateProspecto(prospectoDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response.Message);
        }

        [Authorize]
        [Permission("Prospectos",true)]
        [HttpPut("update-prospecto/{id}")]
        public async Task<IActionResult> UpdateProspecto(int id, ProspectoCreateOrUpdateDTO prospectoDTO)
        {
            var response = await _prospectoManagement.UpdateProspecto(id, prospectoDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }

        [Authorize]
        [Permission("Prospectos",true)]
        [HttpPut("disable-status/{id}")]
        public async Task<IActionResult> StatusProspecto(int id, [FromQuery] int status)
        {
            var response = await _prospectoManagement.StatusProspecto(id, status);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
    }
}