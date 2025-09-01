using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;

namespace AkFacturacionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParameterManagementController : ControllerBase
    {
        private readonly IParameterManagement _parameterManagement;

        public ParameterManagementController(IParameterManagement parameterManagement)
        {
            _parameterManagement = parameterManagement;
        }

        [Authorize]
        [HttpPost("create-parameter")]
        public async Task<IActionResult> CreateParameter(ParameterCreateOrUpdateDTO parameterDTO)
        {
            var response = await _parameterManagement.CreateParameter(parameterDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }

        [Authorize]
        [HttpPut("update-parameter/{parameterId}")]
        public async Task<IActionResult> UpdateParameter(int parameterId, ParameterCreateOrUpdateDTO parameterDTO)
        {
            var response = await _parameterManagement.UpdateParameter(parameterId, parameterDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }

        [Authorize]
        [HttpDelete("delete-parameter/{parameterId}")]
        public async Task<IActionResult> DeleteParameter(int parameterId)
        {
            var response = await _parameterManagement.DeleteParameter(parameterId);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }

        [Authorize]
        [HttpGet("get-parameters")]
        public async Task<IActionResult> GetParameters()
        {
            var parameters = await _parameterManagement.GetParameters();
            return Ok(parameters);
        }

        [Authorize]
        [HttpGet("get-parameter/{parameterId}")]
        public async Task<IActionResult> GetParameterById(int parameterId)
        {
            var parameter = await _parameterManagement.GetParameterById(parameterId);
            if (parameter == null)
            {
                return NotFound();
            }

            return Ok(parameter);
        }
    }
}
