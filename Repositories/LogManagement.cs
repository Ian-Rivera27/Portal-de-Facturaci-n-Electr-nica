using System;
using System.Linq;
using System.Net.NetworkInformation;
using Microsoft.AspNetCore.Http;
using AkFacturacionAPI.Models;
using System.Security.Claims;

namespace AkFacturacionAPI.Repositories
{
    public class LogManagement
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly sAkBillingPDbContext _context;

        public LogManagement(IHttpContextAccessor httpContextAccessor, sAkBillingPDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }
        
        public void ActivityLog(string tabla, string accion, int idRegistro, string elemento, string descripcion)
        {
            try
            {
                var usuarioCreacion = GetAuthenticatedUserId();

                var log = new LogActividad
                {
                    Tabla = tabla,
                    Accion = accion,
                    IdRegistro = idRegistro,
                    Elemento = elemento,
                    Descripcion = descripcion,
                    UsuarioCreacion = usuarioCreacion,
                    FechaHoraCreacion = DateTime.Now
                };

                _context.LogActividads.Add(log);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                ExceptionLog(ex, "Error al registrar actividad.", "ActivityLog");
            }
        }
        
        public void ExceptionLog(Exception ex, string detalle, string proceso)
        {
            try
            {
                var usuarioCreacion = GetAuthenticatedUserId();

                var logError = new LogError
                {
                    Proceso = proceso,
                    Detalle = detalle,
                    Excepcion = ex.Message,
                    InnerExcepcion = ex.InnerException?.Message ?? string.Empty,
                    UsuarioCreacion = usuarioCreacion,
                    FechaHoraCreacion = DateTime.Now
                };

                _context.LogErrors.Add(logError);
                _context.SaveChanges();
            }
            catch (Exception innerEx)
            {
                Console.WriteLine($"Error al registrar ExceptionLog: {innerEx.Message}");
            }
        }
        
        private int GetAuthenticatedUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }

            return 0;
        }
        
        public void LogIngreso(int idUsuario)
        {
            try
            {
                string ipAddress = GetIpAddress();
                string macAddress = GetMacAddress();

                var logIngreso = new LogIngreso
                {
                    IdUsuario = idUsuario,
                    Terminal = $"IP: {ipAddress} | MAC: {macAddress}",
                    FechaIngreso = DateTime.Now
                };

                _context.LogIngresos.Add(logIngreso);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                ExceptionLog(ex, "Error al registrar log de ingreso.", "LogIngreso");
            }
        }

        private string GetIpAddress()
        {
            var ip = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress;
            if (ip == null)
                return "IP desconocida";

            return ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4().ToString() : ip.ToString();
        }

        private string GetMacAddress()
        {
            try
            {
                var macAddress = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(nic =>
                        nic.OperationalStatus == OperationalStatus.Up &&
                        (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet || 
                         nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211))
                    ?.GetPhysicalAddress().ToString();

                return string.IsNullOrEmpty(macAddress) ? "MAC desconocida" : macAddress;
            }
            catch
            {
                return "MAC desconocida";
            }
        }
    }
}
