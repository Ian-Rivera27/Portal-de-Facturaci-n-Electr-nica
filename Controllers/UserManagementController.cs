using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Filters;

namespace AkFacturacionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserManagementController : ControllerBase
    {
        private readonly IUserManagement _userManagement;

        public UserManagementController(IUserManagement userManagement)
        {
            _userManagement = userManagement;
        }

        [Authorize]
        [Permission("Usuarios", true)]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateUser(int id, UserUpdateDTO userUpdateDTO)
        {
            var response = await _userManagement.UpdateUser(id, userUpdateDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [Permission("Usuarios")]
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers([FromQuery] int status)
        {
            var response = await _userManagement.GetUsersByStatus(status);
            if (!response.Success)
                return NotFound(response.Message);

            return Ok(response.Users);
        }

        [Authorize]
        [Permission("Usuarios", true)]
        [HttpPut("change-status/{id}")]
        public async Task<IActionResult> ChangeUserStatus(int id, [FromQuery] int status)
        {
            var response = await _userManagement.ChangeUserStatus(id, status);
            if (!response.Success)
                return BadRequest(response.Message);

            return Ok(response.Message);
        }
        
        [Authorize]
        [HttpPost("recover-password")]
        public async Task<IActionResult> RecoverPassword([FromBody] PasswordRecoveryRequestDTO request)
        {
            var response = await _userManagement.RetrievePassword(request.Email);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDTO changePasswordDTO)
        {
            var response = await _userManagement.ChangePassword(changePasswordDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }

    }
}