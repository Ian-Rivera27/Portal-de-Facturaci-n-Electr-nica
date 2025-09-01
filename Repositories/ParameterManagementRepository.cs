using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using static AkFacturacionAPI.DTOs.ServiceResponses;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkFacturacionAPI.Repositories
{
    public class ParameterManagementRepository : IParameterManagement
    {
        private readonly sAkBillingPDbContext _context;
        private readonly LogManagement _logManagement;

        public ParameterManagementRepository(sAkBillingPDbContext context, LogManagement logManagement)
        {
            _context = context;
            _logManagement = logManagement;

        }
        
        public async Task<string> GetParamValueByName(string paramName)
        {
            var parameter = await _context.Parametros
                .Where(p => p.NombreParametro == paramName)
                .FirstOrDefaultAsync();
            if (parameter != null)
            {
                if (parameter.TipoParametro == "html")
                {
                    try
                    {
                        byte[] data = Convert.FromBase64String(parameter.ValorParametro);
                        return Encoding.UTF8.GetString(data);
                    }
                    catch
                    {
                        return parameter.ValorParametro;
                    }
                }
                return parameter.ValorParametro;
            }
            return null;
        }
        
        public async Task<int?> GetParamValueByName(string paramName, int defaultValue)
        {
            var parameter = await _context.Parametros
                .Where(p => p.NombreParametro == paramName)
                .FirstOrDefaultAsync();
            if (parameter != null && int.TryParse(parameter.ValorParametro, out int value))
            {
                return value;
            }
            return defaultValue;
        }

        public async Task<bool?> GetParamValueByName(string paramName, bool defaultValue)
        {
            var parameter = await _context.Parametros
                .Where(p => p.NombreParametro == paramName)
                .FirstOrDefaultAsync();
            if (parameter != null && bool.TryParse(parameter.ValorParametro, out bool value))
            {
                return value;
            }
            return defaultValue;
        }

        public async Task<GeneralResponse> CreateParameter(ParameterCreateOrUpdateDTO parameterDTO)
        {
            try
            {
                var existeParametro =
                    await _context.Parametros.FirstOrDefaultAsync(
                        p => p.NombreParametro == parameterDTO.NombreParametro);

                if (existeParametro != null)
                {
                    return new GeneralResponse(false,
                        "Ya existe un parametro con ese Nombre. Verifique la información e intente nuevamente.");
                }
                var parameter = new Parametro
                {
                    NombreParametro = parameterDTO.NombreParametro,
                    ValorParametro = parameterDTO.ValorParametro,
                    DescripcionParametro = parameterDTO.DescripcionParametro,
                    TipoParametro = parameterDTO.TipoParametro,
                    Categoria = parameterDTO.Categoria
                };

                await _context.Parametros.AddAsync(parameter);
                await _context.SaveChangesAsync();
                
                _logManagement.ActivityLog("Parametro", "CreateParameter", parameter.IdParametro, parameter.NombreParametro, "Parametro Registrado.");

                return new GeneralResponse(true, "Parámetro creado exitosamente.");
            }
            catch (Exception ex)
            {
                return new GeneralResponse(false, $"Error al crear el parámetro: {ex.Message}");
            }
        }

        public async Task<GeneralResponse> UpdateParameter(int parameterId, ParameterCreateOrUpdateDTO parameterDTO)
        {
            try
            {
                var parameter = await _context.Parametros.FindAsync(parameterId);

                if (parameter == null)
                {
                    return new GeneralResponse(false, "Parámetro no encontrado.");
                }

                if (parameterDTO.TipoParametro == "html")
                {
                    parameter.ValorParametro = Convert.ToBase64String(Encoding.UTF8.GetBytes(parameterDTO.ValorParametro));
                }
                else
                {
                    parameter.ValorParametro = parameterDTO.ValorParametro;
                }

                await _context.SaveChangesAsync();
                _logManagement.ActivityLog(
                    "Parametro", 
                    "UpdateParameter", 
                    parameterId, 
                    parameter.NombreParametro, 
                    "Parametro actualizado."
                );

                return new GeneralResponse(true, "Valor del parámetro actualizado exitosamente.");
            }
            catch (Exception ex)
            {
                return new GeneralResponse(false, $"Error al actualizar el valor del parámetro: {ex.Message}");
            }
        }

        public async Task<GeneralResponse> DeleteParameter(int parameterId)
        {
            try
            {
                var parameter = await _context.Parametros.FindAsync(parameterId);

                if (parameter == null)
                {
                    return new GeneralResponse(false, "Parámetro no encontrado.");
                }

                _context.Parametros.Remove(parameter);
                await _context.SaveChangesAsync();

                
                _logManagement.ActivityLog("Parametro", "DeleteParameter", parameterId, parameter.NombreParametro, $"Parametro eliminado.");
                return new GeneralResponse(true, "Parámetro eliminado exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al eliminar el parametro", "DeleteParameter");
                return new GeneralResponse(false, $"Error al eliminar el parámetro: {ex.Message}");
            }
        }

        public async Task<ParameterResponse> GetParameters()
        {
            try
            {
                var response = new ParameterResponse();

                response.Parameters = await _context.Parametros
                    .Select(p => new ParameterDTO
                    {
                        IdParametro = p.IdParametro,
                        NombreParametro = p.NombreParametro,
                        DescripcionParametro = p.DescripcionParametro,
                        ValorParametro = p.TipoParametro == "html" 
                            ? Encoding.UTF8.GetString(Convert.FromBase64String(p.ValorParametro))
                            : p.ValorParametro,
                        TipoParametro = p.TipoParametro,
                        Categoria = p.Categoria
                    })
                    .OrderBy(p => p.Categoria)
                    .ThenBy(p => p.NombreParametro)
                    .ToListAsync();

                response.SystemScreens = await _context.Pantallas
                    .Where(m => m.PadreId.HasValue)
                    .Select(m => new MenuItemDTO
                    {
                        IdPantalla = m.Id, 
                        IdPadre = m.PadreId.Value,
                        NombrePantalla = m.NombrePantalla,
                        Icono = m.Icono,
                        Posicion = m.Posicion.GetValueOrDefault(),
                        DireccionPantalla = m.DireccionPantalla,
                        SubMenu = new List<MenuItemDTO>()
                    })
                    .OrderBy(m => m.NombrePantalla)
                    .ToListAsync();

                _logManagement.ActivityLog("Parametro", "GetParameters", 0, "Listado", "Consulta de parametros.");
                return response;
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al recuperar parametros", "GetParameters");
                throw;
            }
        }

        public async Task<ParameterDTO> GetParameterById(int parameterId)
        {
            var parameter = await _context.Parametros
                .Select(p => new ParameterDTO
                {
                    IdParametro = p.IdParametro,
                    NombreParametro = p.NombreParametro,
                    DescripcionParametro = p.DescripcionParametro,
                    ValorParametro = p.TipoParametro == "html"
                        ? Encoding.UTF8.GetString(Convert.FromBase64String(p.ValorParametro))
                        : p.ValorParametro,
                    TipoParametro = p.TipoParametro,
                    Categoria = p.Categoria
                })
                .FirstOrDefaultAsync(p => p.IdParametro == parameterId);

            return parameter;
        }
    }
}
