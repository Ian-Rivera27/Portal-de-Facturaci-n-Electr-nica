using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using Microsoft.EntityFrameworkCore;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Repositories
{
    public class RegimenFiscalManagementRepository : IRegimenFiscalManagement
    {
        private readonly sAkBillingPDbContext _context;
        private readonly LogManagement _logManagement;

        public RegimenFiscalManagementRepository(sAkBillingPDbContext context, LogManagement logManagement)
        {
            _context = context;
            _logManagement = logManagement;
        }
        
        public async Task<GeneralResponse> CreateRegimenFiscal(RegimenFiscalUpdateOrCreateDTO regimenFiscalDTO)
        {
            try
            {
                var existeCodigo = await _context.RegimenFiscals
                    .FirstOrDefaultAsync(c => c.Codigo.ToUpper() == regimenFiscalDTO.Codigo.ToUpper());
            
                var existeDescripcion = await _context.RegimenFiscals
                    .FirstOrDefaultAsync(c=>c.Descripcion.ToUpper() == regimenFiscalDTO.Descripcion.ToUpper());

                if (existeCodigo != null)
                {
                    return new GeneralResponse(false, "El codigo ya esta registrado");
                }
                else if (existeDescripcion != null)
                {
                    return new GeneralResponse(false,"La descripcion del Regimen Fiscal ya esta registrado");
                }
            
                var regimenFiscal = new RegimenFiscal
                {
                    Codigo = regimenFiscalDTO.Codigo,
                    Descripcion = regimenFiscalDTO.Descripcion,
                    PersonaFisica = regimenFiscalDTO.PersonaFisica,
                    PersonaMoral = regimenFiscalDTO.PersonaMoral,
                    Activo = true,
                };

                await _context.RegimenFiscals.AddAsync(regimenFiscal);
                await _context.SaveChangesAsync();

                _logManagement.ActivityLog("RegimenFiscal", "CreateRegimenFiscal", regimenFiscal.Id, regimenFiscal.Codigo, "Regimen Fiscal Registrado.");
                return new GeneralResponse(true, "Regimen Fiscal creado exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al crear el Regimen Fiscal.", "CreateRegimenFiscal");
                return new GeneralResponse(false, $"Error al crear el Regimen Fiscal: {ex.Message}");
            }
        }
        
        public async Task<RegimenFiscalListResponse>GetRegimenFiscal(int status)
        {
            try
            {
                IQueryable<RegimenFiscal> regimenFiscalQuery = _context.RegimenFiscals;
                
                if (status == 0)
                {
                    regimenFiscalQuery = regimenFiscalQuery.Where(r => r.Activo == false);
                }
                else if (status == 1)
                {
                    regimenFiscalQuery = regimenFiscalQuery.Where(r => r.Activo== true);
                }

                var regimenFiscal = await regimenFiscalQuery.Select(r => new RegimenFiscalDTO()
                {
                    id = r.Id,
                    Codigo = r.Codigo,
                    Descripcion = r.Descripcion,
                    PersonaFisica = r.PersonaFisica,
                    PersonaMoral = r.PersonaMoral,
                    Activo = r.Activo
                })
                    .ToListAsync();
                if (regimenFiscal == null || !regimenFiscal.Any())
                {
                    return new RegimenFiscalListResponse(false, "No se encontraron Regimenes Fiscales", null);
                }
                _logManagement.ActivityLog("RegimenFiscal", "GetRegimenFiscal", 0, "Listado", "Consulta de Regimenes Fiscales por estado.");
                return new RegimenFiscalListResponse(true, "Regimenes Fiscales recuperados con éxito", regimenFiscal);
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al recuperar Regimenes Fiscales", "GetRegimenFiscal");
                return new RegimenFiscalListResponse(false, $"Se produjo un error al recuperar los Regimenes Fiscales: {ex.Message}", null);
            }
        }

        public async Task<GeneralResponse> UpdateRegimenFiscal(int id, RegimenFiscalUpdateOrCreateDTO regimenFiscalDTO)
        {
            try
            {
                var regimenFiscal = await _context.RegimenFiscals.SingleOrDefaultAsync(r => r.Id == id);
                if (regimenFiscal == null)
                {
                    return new GeneralResponse(false, "Regimen Fiscal no encontrado.");
                }
                
                if (!regimenFiscal.Activo)
                {
                    return new GeneralResponse(false, "No se puede editar el Regimen Fiscal. El Regimen Fiscal está inactivo.");
                }

                if (!string.IsNullOrWhiteSpace(regimenFiscalDTO.Codigo)) regimenFiscal.Codigo = regimenFiscalDTO.Codigo;
                if (!string.IsNullOrWhiteSpace(regimenFiscalDTO.Descripcion)) regimenFiscal.Descripcion = regimenFiscalDTO.Descripcion;
                if (regimenFiscal.PersonaFisica != regimenFiscalDTO.PersonaFisica) regimenFiscal.PersonaFisica = regimenFiscalDTO.PersonaFisica;
                if (regimenFiscal.PersonaMoral != regimenFiscalDTO.PersonaMoral) regimenFiscal.PersonaMoral = regimenFiscalDTO.PersonaMoral;


                _context.RegimenFiscals.Update(regimenFiscal);
                await _context.SaveChangesAsync();
                
                _logManagement.ActivityLog(
                    "RegimenFiscal", 
                    "UpdateRegimenFiscal", 
                    id, 
                    regimenFiscal.Codigo, 
                    "Regimen Fiscal actualizado."
                );
                
                return new GeneralResponse(true, "Regimen Fiscal actualizado con exito");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al actualizar el Regimen Fiscal", "UpdateRegimenFiscal");
                return new GeneralResponse(false, $"Error al actualizar el Regimen Fiscal: {ex.Message}");
            }
        }
        
        public async Task<GeneralResponse> StatusRegimenFiscal(int id, int status)
        {
            try
            {
                var regimenFiscal = await _context.RegimenFiscals.SingleOrDefaultAsync(r => r.Id == id);
                if (regimenFiscal == null)
                {
                    return new GeneralResponse(false, "Regimen Fiscal no encontrado");
                }

                if (status == 0)
                {
                    var existeUsoEnRegimen = await _context.RegimenFiscalUsoCfdis
                        .AnyAsync(r => r.RegimenFiscalId == id);
                    
                    if (existeUsoEnRegimen)
                    {
                        return new GeneralResponse(
                            false, 
                            "No se puede desactivar este Regimen Fiscal porque está en uso. " +
                            "Debe actualizar los registros asociados antes de desactivarlo."
                        );
                    }
                    
                    regimenFiscal.Activo = false;
                }
                else if (status == 1)
                {
                    regimenFiscal.Activo = true;
                }
                else
                {
                    return new GeneralResponse(false, "Valor de estado no valido.");
                }

                _context.RegimenFiscals.Update(regimenFiscal);
                await _context.SaveChangesAsync();
                
                string action = status == 0 ? "desactivado" : "activado";
                _logManagement.ActivityLog("RegimenFiscal", "StatusRegimenFiscal", id, regimenFiscal.Codigo, $"Regimen Fiscal {action}.");
                return new GeneralResponse(true, $"Regimen Fiscal {action} exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al cambiar estado del Regimen Fiscal", "StatusRegimenFiscal");
                return new GeneralResponse(false, $"Se produjo un error al cambiar el estado del Regimen Fiscal: {ex.Message}");
            }
        }
    }
}