using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Filters;

namespace AkFacturacionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleManagementController : ControllerBase
    {
        private readonly IRoleManagement _roleManagement;

        public RoleManagementController(IRoleManagement roleManagement)
        {
            _roleManagement = roleManagement;
        }

        [Authorize]
        [Permission("Roles", true)]
        [HttpPost("create-role")]
        public async Task<IActionResult> CreateRoleWithPermissions(RolePermissionCreateOrUpdateDTO rolePermissionDTO)
        {
            var response = await _roleManagement.CreateUserType(rolePermissionDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [Permission("Roles", true)]
        [HttpPut("update-role/{roleId}")]
        public async Task<IActionResult> UpdateRole(int roleId, RolePermissionCreateOrUpdateDTO rolePermissionDTO)
        {
            var response = await _roleManagement.UpdateUserType(roleId, rolePermissionDTO);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }
        
        [Authorize]
        [Permission("Roles", true)]
        [HttpPut("change-user-type-status/{id}")]
        public async Task<IActionResult> ChangeUserTypeStatus(int id, [FromQuery] int status)
        {
            var response = await _roleManagement.ChangeUserTypeStatus(id, status);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Message);
        }

        [Authorize]
        [Permission("Roles", true)]
        [HttpGet("get-user-types")]
        public async Task<IActionResult> GetUserTypesWithPermissions([FromQuery] int status)
        {
            var response = await _roleManagement.GetUserTypes(status);

            if (!response.Success)
            {
                return BadRequest(response.Message);
            }

            return Ok(response.Users);
        }
    }
}