using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using Microsoft.AspNetCore.Identity;
using static AkFacturacionAPI.DTOs.ServiceResponses;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace AkFacturacionAPI.Repositories
{
    public class JwtAccountRepository : IJwtAccount
    {
        private readonly sAkBillingPDbContext _context;
        private readonly IConfiguration _config;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly EmailService _emailService;
        private readonly IParameterManagement _parameterManagement;
        private readonly LogManagement _logManagement;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public JwtAccountRepository(sAkBillingPDbContext context, IConfiguration config, IPasswordHasher<Usuario> passwordHasher, EmailService emailService,
            IParameterManagement parameterManagement, LogManagement logManagement, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _config = config;
            _passwordHasher = passwordHasher;
            _emailService = emailService;
            _parameterManagement = parameterManagement;
            _logManagement = logManagement;
            _httpContextAccessor = httpContextAccessor;
        }

public async Task<GeneralResponse> Register(UserRegisterDTO userDTO)
        {
            if (userDTO == null) return new GeneralResponse(false, "El modelo está vacío");

            var existingUser = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == userDTO.Email);

            if (existingUser != null)
            {
                if (existingUser.Activo)
                {
                    return new GeneralResponse(false, "El correo electrónico ya está en uso.");
                }
                else
                {
                    return new GeneralResponse(false, "El usuario con este email está desactivado y no podrá ser utilizado.");
                }
            }
            
            var newUser = new Usuario
            {
                Correo = userDTO.Email,
                Nombre = userDTO.Nombre,
                Apaterno = userDTO.APaterno,
                Amaterno = userDTO.AMaterno,
                Area = userDTO.Area,
                Activo = true,
                FechaContrasena = DateTime.Now,
                ModoRecuperacion = false,
                Numero = userDTO.Numero,
                TipoUsuarioId = userDTO.TipoUsuario
            };
            
            newUser.Contrasena = _passwordHasher.HashPassword(newUser, userDTO.Password);
            _context.Usuarios.Add(newUser);
            await _context.SaveChangesAsync();
            
            _logManagement.ActivityLog("Usuarios", "Registro", newUser.Id, newUser.Correo, "Usuario registrado");
            _logManagement.LogIngreso(newUser.Id);
            
            string systemName = await _parameterManagement.GetParamValueByName("systemName");
            string emailText = await _parameterManagement.GetParamValueByName("textoNuevoUsuario");
            string systemLink = await _parameterManagement.GetParamValueByName("systemLink");
            string link = $"<a href='{systemLink}' target='_blank'>ingresa aquí</a>";

            emailText = emailText
                .Replace("#NOMBRE", newUser.Nombre)
                .Replace("#systemName", systemName)
                .Replace("#LIGA", link)
                .Replace("#PASS", userDTO.Password);

            var correo = new Correo
            {
                CorreoDestino = newUser.Correo,
                Asunto = "Creación de usuario",
                CuerpoCorreo = emailText,
                Enviado = false,
                HoraCreacion = DateTime.Now
            };

            _context.Correos.Add(correo);
            await _context.SaveChangesAsync();
            
            bool emailSent = await _emailService.SendEmailAsync(newUser.Correo, "Creación de usuario", emailText);
            
            correo.Enviado = emailSent;
            correo.HoraEnvio = DateTime.Now;
            _context.Correos.Update(correo);
            await _context.SaveChangesAsync();

            return new GeneralResponse(true, "Usuario registrado exitosamente");
        }

        public async Task<LoginResponse> Login(LoginDTO loginDTO)
        {
            if (loginDTO == null)
                return new LoginResponse(false, null!, "El contenedor de inicio de sesión está vacío");

            var user = await _context.Usuarios.SingleOrDefaultAsync(u => u.Correo == loginDTO.Email);

            if (user == null || !user.Activo)
                return new LoginResponse(false, null!, "Correo electrónico o contraseña no válidos");
            
            if (user.ModoRecuperacion)
            {
                var tempPasswordResult = _passwordHasher.VerifyHashedPassword(user, user.ContrasenaTemporal, loginDTO.Password);
                if (tempPasswordResult == PasswordVerificationResult.Success)
                {
                    _context.Usuarios.Update(user);
                    await _context.SaveChangesAsync();

                    var recoveryUserSession = new UserSession(user.Id.ToString(), user.Nombre, user.Correo, "User");
                    string recoveryToken = GenerateToken(recoveryUserSession);

                    return new LoginResponse(true, recoveryToken, "Inicio de sesión exitoso con contraseña temporal.");
                }
            }
            
            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(user, user.Contrasena, loginDTO.Password);
            if (passwordVerificationResult != PasswordVerificationResult.Success)
                return new LoginResponse(false, null!, "Correo electrónico o contraseña no válidos");

            var userSession = new UserSession(user.Id.ToString(), user.Nombre, user.Correo, "User");
            string token = GenerateToken(userSession);
            
            _logManagement.LogIngreso(user.Id);
            
            return new LoginResponse(true, token, "Inicio de sesión exitoso");
        }
        
        private string GenerateToken(UserSession user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
    }
