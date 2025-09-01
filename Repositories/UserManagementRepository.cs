using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Filters;
using AkFacturacionAPI.Models;
using Microsoft.AspNetCore.Identity;
using static AkFacturacionAPI.DTOs.ServiceResponses;
using Microsoft.EntityFrameworkCore;

namespace AkFacturacionAPI.Repositories
{
    public class UserManagementRepository : IUserManagement
    {
        private readonly sAkBillingPDbContext _context;
        private readonly EmailService _emailService;
        private readonly IParameterManagement _parameterManagement;
        private readonly LogManagement _logManagement;

        public UserManagementRepository(sAkBillingPDbContext context, EmailService emailService, IParameterManagement parameterManagement, LogManagement logManagement)
        {
            _context = context;
            _emailService = emailService;
            _parameterManagement = parameterManagement;
            _logManagement = logManagement;
        }

        public async Task<GeneralResponse> UpdateUser(int id, UserUpdateDTO userUpdateDTO)
        {
            try
            {
                var user = await _context.Usuarios.SingleOrDefaultAsync(u => u.Id == id);
                if (user == null)
                {
                    return new GeneralResponse(false, "Usuario no encontrado");
                }
            
                if (!user.Activo)
                {
                    return new GeneralResponse(false, "No se puede editar el usuario. El usuario está inactivo.");
                }
            
                if (!string.IsNullOrEmpty(userUpdateDTO.Nombre))
                    user.Nombre = userUpdateDTO.Nombre;

                if (!string.IsNullOrEmpty(userUpdateDTO.APaterno))
                    user.Apaterno = userUpdateDTO.APaterno;

                if (!string.IsNullOrEmpty(userUpdateDTO.AMaterno))
                    user.Amaterno = userUpdateDTO.AMaterno;

                if (!string.IsNullOrEmpty(userUpdateDTO.Area))
                    user.Area = userUpdateDTO.Area;

                if (!string.IsNullOrEmpty(userUpdateDTO.Correo))
                    user.Correo = userUpdateDTO.Correo;

                if (!string.IsNullOrEmpty(userUpdateDTO.Numero))
                    user.Numero = userUpdateDTO.Numero;
            
                if (userUpdateDTO.TipoUsuario != 0)
                    user.TipoUsuarioId = userUpdateDTO.TipoUsuario;

                _context.Usuarios.Update(user);
                await _context.SaveChangesAsync();

                _logManagement.ActivityLog("Usuarios", "Actualizar", id, user.Nombre, "Usuario actualizado.");
                
                return new GeneralResponse(true, "Usuario actualizado con éxito");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al actualizar usuario", "UpdateUser");
                return new GeneralResponse(false, "Error al actualizar el usuario.");
            }
        }

        public async Task<UserListResponse> GetUsersByStatus(int status)
        {
            try
            {
                IQueryable<Usuario> query = _context.Usuarios;

                if (status == 0)
                {
                    query = query.Where(u => !u.Activo);
                }
                else if (status == 1)
                {
                    query = query.Where(u => u.Activo);
                }

                var users = await query.Select(u => new UserDTO
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    APaterno = u.Apaterno,
                    AMaterno = u.Amaterno,
                    Area = u.Area,
                    Email = u.Correo,
                    TipoUsuario = u.TipoUsuarioId,
                    Numero = u.Numero,
                }).ToListAsync();

                if (users == null || !users.Any())
                {
                    return new UserListResponse(false, "No se encontraron usuarios.", null);
                }
                
                _logManagement.ActivityLog("Usuarios", "Consultar", 0, "Listado", "Consulta de usuarios por estado.");   
                return new UserListResponse(true, "Usuarios recuperados con éxito", users);
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al recuperar usuarios", "GetUsersByStatus");
                return new UserListResponse(false, $"Se produjo un error al recuperar usuarios: {ex.Message}", null);
            }
        }
        
        public async Task<GeneralResponse> ChangeUserStatus(int id, int status)
        {
            try
            {
                var user = await _context.Usuarios.SingleOrDefaultAsync(u => u.Id == id);
                if (user == null)
                {
                    return new GeneralResponse(false, "Usuario no encontrado.");
                }

                if (status == 0)
                {
                    // Desactivar el usuario
                    user.Activo = false;
                }
                else if (status == 1)
                {
                    // Activar el usuario
                    user.Activo = true;
                }
                else
                {
                    return new GeneralResponse(false, "Valor de estado no válido.");
                }

                _context.Usuarios.Update(user);
                await _context.SaveChangesAsync();

                string action = status == 0 ? "desactivado" : "activado";
                _logManagement.ActivityLog("Usuarios", "Cambio de estado", id, user.Nombre, $"Usuario {action}.");
                return new GeneralResponse(true, $"Usuario {action} exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al cambiar estado del usuario", "ChangeUserStatus");
                return new GeneralResponse(false, $"Se produjo un error al cambiar el estado del usuario: {ex.Message}");
            }
        }
        
        public async Task<GeneralResponse> RetrievePassword(string email)
        {
            try
            {
                var user = await _context.Usuarios.SingleOrDefaultAsync(u => u.Correo == email && u.Activo);

            if (user == null)
            {
                return new GeneralResponse(false, "Correo no encontrado o usuario inactivo.");
            }
            
            string newPass = Utilities.GetRandomAlphanumericCode(8);
            var hasher = new PasswordHasher<Usuario>();
            user.ContrasenaTemporal = hasher.HashPassword(user, newPass);
            user.ModoRecuperacion = true;

            _context.Usuarios.Update(user);
            await _context.SaveChangesAsync();
            
            _logManagement.ActivityLog("Usuarios", "Recuperación de contraseña", user.Id, user.Nombre, "Contraseña recuperada.");
            
            string systemName = await _parameterManagement.GetParamValueByName("systemName");
            string emailText = await _parameterManagement.GetParamValueByName("textoRecuperacion");
            string systemLink = await _parameterManagement.GetParamValueByName("systemLink");

            string link = $"<a href='{systemLink}' target='_blank'>ingresa aquí</a>";
            emailText = emailText.Replace("#NOMBRE", user.Nombre)
                .Replace("#systemName", systemName)
                .Replace("#LIGA", link)
                .Replace("#PASS", newPass);
            
            var correo = new Correo
            {
                CorreoDestino = user.Correo,
                Asunto = "Recuperación de contraseña",
                CuerpoCorreo = emailText,
                Enviado = false,
                HoraCreacion = DateTime.Now
            };

            _context.Correos.Add(correo);
            await _context.SaveChangesAsync();
            
            bool emailSent = await _emailService.SendEmailAsync(user.Correo, "Recuperación de contraseña", emailText);
            
            correo.Enviado = emailSent;
            correo.HoraEnvio = DateTime.Now;
            _context.Correos.Update(correo);
            await _context.SaveChangesAsync();

            return new GeneralResponse(true, "Correo de recuperación enviado exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al recuperar contraseña", "RetrievePassword");
                return new GeneralResponse(false, "Error al recuperar la contraseña.");
            }
            
        }
        public async Task<GeneralResponse> ChangePassword(ChangePasswordDTO changePasswordDTO)
        {
            try
            {
                var user = await _context.Usuarios.SingleOrDefaultAsync(u => u.Id == changePasswordDTO.UserId);
    
                if (user == null)
                {
                    return new GeneralResponse(false, "Usuario no encontrado.");
                }

                var hasher = new PasswordHasher<Usuario>();
    
                if (user.ModoRecuperacion)
                {
                    var result = hasher.VerifyHashedPassword(user, user.ContrasenaTemporal, changePasswordDTO.CurrentPassword);
                    if (result != PasswordVerificationResult.Success)
                    {
                        return new GeneralResponse(false, "La contraseña temporal no es correcta.");
                    }
                }
                else
                {
                    var result = hasher.VerifyHashedPassword(user, user.Contrasena, changePasswordDTO.CurrentPassword);
                    if (result != PasswordVerificationResult.Success)
                    {
                        return new GeneralResponse(false, "La contraseña actual no es correcta.");
                    }
                }
            
                user.Contrasena = hasher.HashPassword(user, changePasswordDTO.NewPassword);
                user.ModoRecuperacion = false;
                user.ContrasenaTemporal = null;

                _context.Usuarios.Update(user);
                await _context.SaveChangesAsync();
                
                _logManagement.ActivityLog("Usuarios", "Cambio de contraseña", user.Id, user.Nombre, "Contraseña cambiada.");
                
                return new GeneralResponse(true, "Contraseña cambiada exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al cambiar contraseña", "ChangePassword");
                return new GeneralResponse(false, "Error al cambiar la contraseña.");
            }
        }
    }
    
    public static class Utilities
    {
        public static string GetRandomAlphanumericCode(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }

}