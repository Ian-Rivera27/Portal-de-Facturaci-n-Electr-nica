using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AkFacturacionAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;

[ApiController]
[Route("api/[controller]")]
public class ClienteManagementController : ControllerBase
{
    private readonly IClienteManagement _clienteManagement;

    public ClienteManagementController(IClienteManagement clienteManagement)
    {
        _clienteManagement = clienteManagement;
    }

    [Authorize]
    [Permission("Clientes")]
    [HttpGet("get-clientes")]
    public async Task<IActionResult> GetAllClientes([FromQuery] int status)
    {
        var response = await _clienteManagement.GetAllClientes(status);
        if (!response.Success)
        {
            return BadRequest(response.Message); 
        }
        return Ok(response.Clientes);
    }
    [Authorize]
    [Permission("Clientes", true)]
    [HttpPost("create-cliente")]
    public async Task<IActionResult> InsertCliente([FromBody] ClienteCreateOrUpdateDTO clienteDTO)
    {
        var response = await _clienteManagement.InsertCliente(clienteDTO);
        if (!response.Success)
        {
            return BadRequest(response.Message);
        }
        return Ok(response.Message);

    }

    [Authorize]
    [Permission("Clientes", true)]
    [HttpPut("update-cliente/{id}")]
    public async Task<IActionResult> UpdateCliente(int id, [FromBody] ClienteCreateOrUpdateDTO clienteDTO)
    {
        var response = await _clienteManagement.UpdateCliente(id, clienteDTO);
        if (!response.Success)
        {
            return BadRequest(response.Message);
        }
        return Ok(response.Message);
    }

    [Authorize]
    [Permission("Clientes", true)]
    [HttpPut("activate-deactivate-cliente/{id}")]
    public async Task<IActionResult> DeleteCliente(int id, [FromQuery] int Status)
    {
        var response = await _clienteManagement.StatusCliente(id, Status);
        if (!response.Success)
        {
            return BadRequest(response.Message);
        }
        return Ok(response.Message);
    }
}