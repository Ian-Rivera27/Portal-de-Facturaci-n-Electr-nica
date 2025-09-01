using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using Microsoft.EntityFrameworkCore;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Repositories
{
    public class UsosCFDiManagementRepository : IUsosCFDiManagement
    {
        private readonly sAkBillingPDbContext _context;
        private readonly LogManagement _logManagement;

        public UsosCFDiManagementRepository(sAkBillingPDbContext context, LogManagement logManagement)
        {
            _context = context;
            _logManagement = logManagement;
            
        }
        
        public async Task<GeneralResponse> CreateUsosCFDi(UsoCDFiCreateorUpdateDTO usoCFDiDTO)
        {
            try
            {
                var existeCodigo = await _context.UsoCfdis
                    .FirstOrDefaultAsync(u => u.Codigo.ToUpper() == usoCFDiDTO.Codigo.ToUpper());
            
                var existeDescripcion = await _context.UsoCfdis
                    .FirstOrDefaultAsync(u=>u.Descripcion.ToUpper() == usoCFDiDTO.Descripcion.ToUpper());

                if (existeCodigo != null)
                {
                    return new GeneralResponse(false, "El codigo ya esta registrado");
                }
                else if (existeDescripcion != null)
                {
                    return new GeneralResponse(false,"La descripcion del Uso del CDFi ya esta registrado");
                }
            
                var usoCFDi = new UsoCfdi
                {
                    Codigo = usoCFDiDTO.Codigo,
                    Descripcion = usoCFDiDTO.Descripcion,
                    Activo = true
                };

                await _context.UsoCfdis.AddAsync(usoCFDi);
                await _context.SaveChangesAsync();

                _logManagement.ActivityLog("UsoCFDI", "CreateUsosCFDi", usoCFDi.Id, usoCFDi.Codigo, "Uso de CFDi Registrado.");
                return new GeneralResponse(true, "Uso de CFDi creado exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al crear el uso de CFDi.", "CreateUsosCFDi");
                return new GeneralResponse(false, $"Error al crear el uso de CFDi: {ex.Message}");
            }
        }
        
        public async Task<UsosCFDiListResponse>GetUsosCFDi(int status)
        {
            try
            {
                IQueryable<UsoCfdi> usosCfdisQuery = _context.UsoCfdis;
                
                if (status == 0)
                {
                    usosCfdisQuery = usosCfdisQuery.Where(u => u.Activo == false);
                }
                else if (status == 1)
                {
                    usosCfdisQuery = usosCfdisQuery.Where(u => u.Activo== true);
                }

                var usoscfdi = await usosCfdisQuery.Select(u => new UsoCDFiDTO
                {
                    id = u.Id,
                    Codigo = u.Codigo,
                    Descripcion = u.Descripcion,
                    Activo = u.Activo
                })
                    .ToListAsync();
                if (usoscfdi == null || !usoscfdi.Any())
                {
                    return new UsosCFDiListResponse(false, "No se encontraron usos de CFDi", null);
                }
                _logManagement.ActivityLog("UsoCFDI", "GetUsosCFDi", 0, "Listado", "Consulta de usos de CFDi por estado.");
                return new UsosCFDiListResponse(true, "Usos de CFDi recuperados con éxito", usoscfdi);
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al recuperar usos de CFDi", "GetUsosCFDi");
                return new UsosCFDiListResponse(false, $"Se produjo un error al recuperar los usos de CFDi: {ex.Message}", null);
            }
        }

        public async Task<GeneralResponse> UpdateUsoCFDI(int id, UsoCDFiCreateorUpdateDTO usoCFDiDTO)
        {
            try
            {
                var usoCFDI = await _context.UsoCfdis.SingleOrDefaultAsync(u => u.Id == id);
                if (usoCFDI == null)
                {
                    return new GeneralResponse(false, "Uso de CFDi no encontrado.");
                }
                
                if (!usoCFDI.Activo)
                {
                    return new GeneralResponse(false, "No se puede editar el uso del CFDi. El uso del CFDi está inactivo.");
                }

                if (!string.IsNullOrWhiteSpace(usoCFDiDTO.Codigo)) usoCFDI.Codigo = usoCFDiDTO.Codigo;
                if (!string.IsNullOrWhiteSpace(usoCFDiDTO.Descripcion)) usoCFDI.Descripcion = usoCFDiDTO.Descripcion;


                _context.UsoCfdis.Update(usoCFDI);
                await _context.SaveChangesAsync();
                
                _logManagement.ActivityLog(
                    "UsoCFDI", 
                    "UpdateUsoCFDI", 
                    id, 
                    usoCFDI.Codigo, 
                    "Uso del CFDi actualizado."
                );
                return new GeneralResponse(true, "Uso de CFDi actualizado con exito");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al actualizar el uso del CFDi", "UpdateUsoCFDI");
                return new GeneralResponse(false, $"Error al actualizar el uso del CFDi: {ex.Message}");
            }
        }
        
        public async Task<GeneralResponse> StatusUsoCFDi(int id, int status)
        {
            try
            {
                var usoCFDi = await _context.UsoCfdis.SingleOrDefaultAsync(u => u.Id == id);
                if (usoCFDi == null)
                {
                    return new GeneralResponse(false, "Uso de CFDi no encontrado");
                }

                if (status == 0)
                {
                    var existeUsoEnRegimen = await _context.RegimenFiscalUsoCfdis
                        .AnyAsync(r => r.UsoCfdiid == id);
                    
                    if (existeUsoEnRegimen)
                    {
                        return new GeneralResponse(
                            false, 
                            "No se puede desactivar este Uso de CFDi porque está en uso. " +
                            "Debe actualizar los registros asociados antes de desactivarlo."
                        );
                    }
                    
                    usoCFDi.Activo = false;
                }
                else if (status == 1)
                {
                    usoCFDi.Activo = true;
                }
                else
                {
                    return new GeneralResponse(false, "Valor de estado no valido.");
                }

                _context.UsoCfdis.Update(usoCFDi);
                await _context.SaveChangesAsync();
                
                string action = status == 0 ? "desactivado" : "activado";
                _logManagement.ActivityLog("UsoCFDI", "StatusUsoCFDi", id, usoCFDi.Codigo, $"Uso del CFDi {action}.");
                return new GeneralResponse(true, $"Uso de CFDi {action} exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al cambiar estado del uso del CFDi", "StatusUsoCFDi");
                return new GeneralResponse(false, $"Se produjo un error al cambiar el estado del uso del CFDi: {ex.Message}");
            }
        }
    }
}