using Microsoft.AspNetCore.Mvc;
using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;

namespace AkFacturacionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JwtAccountController : ControllerBase
    {
        private readonly IJwtAccount _jwtAccount;

        public JwtAccountController(IJwtAccount jwtAccount)
        {
            _jwtAccount = jwtAccount;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDTO userDTO)
        {
            var response = await _jwtAccount.Register(userDTO);
            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            var response = await _jwtAccount.Login(loginDTO);
            return Ok(response);
        }
    }
}