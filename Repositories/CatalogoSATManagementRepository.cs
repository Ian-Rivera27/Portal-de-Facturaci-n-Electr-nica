using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using Microsoft.EntityFrameworkCore;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Repositories
{
public class CatalogoSATManagementRepository : ICatalogoSATManagement
{
    private readonly sAkBillingPDbContext _context;
    private readonly LogManagement _logManagement;

    public CatalogoSATManagementRepository(sAkBillingPDbContext context, LogManagement logManagement)
    {
        _context = context;
        _logManagement = logManagement;
    }

    public async Task<GeneralResponse> CreateCatalogoSAT(CatalogoSATDTOCreateOrUpdateDTO catalogoSat)
    {
        try
        {
            var existeCodigo = await _context.CatalogoSats
                .FirstOrDefaultAsync(c => c.Codigo.ToUpper() == catalogoSat.Codigo.ToUpper());
            
            var existeDescripcion = await _context.CatalogoSats
                .FirstOrDefaultAsync(c=>c.Descripcion.ToUpper() == catalogoSat.Descripcion.ToUpper());

            if (existeCodigo != null)
            {
                return new GeneralResponse(false, "El codigo ya esta registrado");
            }
            else if (existeDescripcion != null)
            {
                return new GeneralResponse(false,"La descripcion del catalogo ya esta registrada");
            }
            
            var catalogo = new CatalogoSat
            {
                Codigo = catalogoSat.Codigo,
                Descripcion = catalogoSat.Descripcion,
                TipoCatalogo = catalogoSat.TipoCatalogo,
                Activo = true,
                FechaCreacion = DateTime.Now,
            };

            await _context.CatalogoSats.AddAsync(catalogo);
            await _context.SaveChangesAsync();
            
            _logManagement.ActivityLog("CatalogoSAT", "CreateCatalogoSAT", catalogo.Id, catalogo.Codigo, "Catalogo Registrado.");

            return new GeneralResponse(true, "Catalogo creado exitosamente.");
        }
        catch (Exception ex)
        {
            _logManagement.ExceptionLog(ex, "Error al crear el catalogo.", "CreateCatalogoSAT");
            return new GeneralResponse(false, $"Error al crear el catalogo: {ex.Message}");
        }
    }

    public async Task<GeneralResponse> CreateRegimenFiscalUsoCFDI(RegimenFiscalUsoCFDiCreateOrUpdateDTO regimenFiscalUsoCFDiDTO)
{
    try
    {
        var regimenFiscal = await _context.RegimenFiscals
            .FirstOrDefaultAsync(r => r.Codigo.ToUpper() == regimenFiscalUsoCFDiDTO.RegimenFiscalCodigo.ToUpper());
        
        var usoCFDI = await _context.UsoCfdis
            .FirstOrDefaultAsync(u => u.Codigo.ToUpper() == regimenFiscalUsoCFDiDTO.UsoCFDICodigo.ToUpper());
        
        if (regimenFiscal == null)
            return new GeneralResponse(false, "El código del Régimen Fiscal no existe.");
        
        if (usoCFDI == null)
            return new GeneralResponse(false, "El código del Uso de CFDI no existe.");
        
        if (!regimenFiscal.Activo || !usoCFDI.Activo)
        {
            return new GeneralResponse(
                false, 
                "El Régimen Fiscal o el Uso de CFDI no están activos. No se puede crear la relación."
            );
        }
        
        var existeRelacion = await _context.RegimenFiscalUsoCfdis
            .FirstOrDefaultAsync(r => 
                r.RegimenFiscalId == regimenFiscal.Id &&
                r.UsoCfdiid == usoCFDI.Id);

        if (existeRelacion != null)
        {
            return new GeneralResponse(false, "Ya existe una relación entre este Régimen Fiscal y Uso de CFDI.");
        }
        
        var regimenFiscalUsoCFDi = new RegimenFiscalUsoCfdi
        {
            RegimenFiscalId = regimenFiscal.Id,
            UsoCfdiid = usoCFDI.Id,
            Activo = true
        };

        await _context.RegimenFiscalUsoCfdis.AddAsync(regimenFiscalUsoCFDi);
        await _context.SaveChangesAsync();

        _logManagement.ActivityLog("RegimenFiscalUsoCFDI", "CreateRegimenFiscalUsoCFDI", regimenFiscalUsoCFDi.Id, regimenFiscal.Codigo, "Catalogo de Regimen Fiscal con Uso de CFDI Registrado.");
        return new GeneralResponse(true, "El Régimen Fiscal y el Uso de CFDI se han relacionado exitosamente.");
    }
    catch (Exception ex)
    {
        _logManagement.ExceptionLog(ex, "Error al crear el catalogo de Regimen Fiscal con Uso de CFDI.", "CreateRegimenFiscalUsoCFDI");
        return new GeneralResponse(false, $"Error al crear la relación: {ex.Message}");
    }
}
    
    public async Task<RegimenFiscalUsoCFDiListResponse> GetRegimenesFiscalesConUsosCFDI(int status)
    {
        try
        {
            IQueryable<RegimenFiscalUsoCfdi> query = _context.RegimenFiscalUsoCfdis
                .Include(r => r.RegimenFiscal)
                .Include(r => r.UsoCfdi);
            
            if (status == 0)
            {
                query = query.Where(r => !r.Activo);
            }
            else if (status == 1)
            {
                query = query.Where(r => r.Activo);
            }
            
            var regimenesConUsos = await query.Select(r => new RegimenFiscalUsoCFDiDTO
            {
                id = r.Id,
                RegimenFiscalId = r.RegimenFiscal.Id,
                RegimenFiscalCodigo = r.RegimenFiscal.Codigo,
                RegimenFiscalDescripcion = r.RegimenFiscal.Descripcion,
                PersonaFisica = r.RegimenFiscal.PersonaFisica,
                PersonaMoral = r.RegimenFiscal.PersonaMoral,
                UsoCFDIId = r.UsoCfdi.Id,
                UsoCFDICodigo = r.UsoCfdi.Codigo,
                UsoCFDIDescripcion = r.UsoCfdi.Descripcion,
                Activo = r.Activo
            }).ToListAsync();
            
            if (regimenesConUsos == null || !regimenesConUsos.Any())
            {
                return new RegimenFiscalUsoCFDiListResponse(
                    false, 
                    "No se encontraron Regímenes Fiscales con Usos de CFDI", 
                    null
                );
            }

            _logManagement.ActivityLog("RegimenFiscalUsoCFDI", "GetRegimenesFiscalesConUsosCFDI", 0, "Listado", "Consulta de Regimen Fiscal Con Usos de CFDI.");
            return new RegimenFiscalUsoCFDiListResponse(
                true, 
                "Regímenes Fiscales con Usos de CFDI recuperados con éxito", 
                regimenesConUsos
            );
        }
        catch (Exception ex)
        {
            _logManagement.ExceptionLog(ex, "Error al recuperar Regímenes Fiscales con Usos de CFDI", "GetRegimenesFiscalesConUsosCFDI");
            return new RegimenFiscalUsoCFDiListResponse(
                false, 
                $"Se produjo un error al recuperar los Regímenes Fiscales con Usos de CFDI: {ex.Message}", 
                null
            );
        }
    }
    
    public async Task<CatalogoSATListResponse> GetCatalogoSAT(int status)
{
    try
    {
        IQueryable<CatalogoSat> queryCatalogo = _context.CatalogoSats.AsQueryable();

        if (status == 0)
        {
            queryCatalogo = queryCatalogo.Where(c => !c.Activo);
        }
        else if (status == 1)
        {
            queryCatalogo = queryCatalogo.Where(c => c.Activo);
        }

        var catalogoSATDTOs = queryCatalogo
            .Select((CatalogoSat c) => new CatalogoSATDTO 
            {
                Id = c.Id,
                Codigo = c.Codigo,
                Descripcion = c.Descripcion,
                TipoCatalogo = c.TipoCatalogo,
                Activo = c.Activo,
                FechaCreacion = c.FechaCreacion,
            }).ToList();


        if (catalogoSATDTOs == null || !catalogoSATDTOs.Any())
        {
            return new CatalogoSATListResponse(false, "No se encontraron catálogos.", null);
        }

        _logManagement.ActivityLog("CatalogoSAT", "GetCatalogoSAT", 0, "Listado", "Consulta de Catalogos.");
        return new CatalogoSATListResponse(true, "Catálogos recuperados con éxito", catalogoSATDTOs);
    }
    catch (Exception ex)
    {
        _logManagement.ExceptionLog(ex, "Error al recuperar los catalogos", "GetCatalogoSAT");
        return new CatalogoSATListResponse(false, $"Se produjo un error al recuperar los catálogos: {ex.Message}", null);
    }
}

public async Task<GeneralResponse> UpdateRegimenesFiscalesConUsosCFDI(int id, RegimenFiscalUsoCFDiCreateOrUpdateDTO regimenFiscalUsoCfDiDTO)
{
    try
    {
        var rfucfdi = await _context.RegimenFiscalUsoCfdis
            .SingleOrDefaultAsync(c => c.Id == id);
        
        if (rfucfdi == null)
        {
            return new GeneralResponse(false, "Régimen Fiscal con Uso de CFDI no encontrado.");
        }

        if (!rfucfdi.Activo)
        {
            return new GeneralResponse(false, "No se puede editar la relación. La relación está inactiva.");
        }
        
        string regimenCodigo = regimenFiscalUsoCfDiDTO.RegimenFiscalCodigo.ToUpper();
        string usoCFDICodigo = regimenFiscalUsoCfDiDTO.UsoCFDICodigo.ToUpper();

        var regimenFiscal = await _context.RegimenFiscals
            .FirstOrDefaultAsync(r => r.Codigo.ToUpper() == regimenCodigo);

        var usoCFDI = await _context.UsoCfdis
            .FirstOrDefaultAsync(u => u.Codigo.ToUpper() == usoCFDICodigo);

        if (regimenFiscal == null)
        {
            return new GeneralResponse(false, "El código del Régimen Fiscal no existe.");
        }

        if (usoCFDI == null)
        {
            return new GeneralResponse(false, "El código del Uso de CFDI no existe.");
        }
        
        var existeRelacion = await _context.RegimenFiscalUsoCfdis
            .AnyAsync(r => 
                r.RegimenFiscalId == regimenFiscal.Id &&
                r.UsoCfdiid == usoCFDI.Id && 
                r.Id != id);

        if (existeRelacion)
        {
            return new GeneralResponse(false, "Ya existe una relación entre este Régimen Fiscal y Uso de CFDI.");
        }
        
        rfucfdi.RegimenFiscalId = regimenFiscal.Id;
        rfucfdi.UsoCfdiid = usoCFDI.Id;

        _context.RegimenFiscalUsoCfdis.Update(rfucfdi);
        await _context.SaveChangesAsync();

        _logManagement.ActivityLog(
            "RegimenFiscalUsoCFDI", 
            "UpdateRegimenesFiscalesConUsosCFDI", 
            id, 
            "Regimen Fiscal con uso de CFDi", 
            "Regimen Fiscal con uso de CFDi actualizado."
        );
        return new GeneralResponse(true, "Régimen Fiscal con Uso de CFDI actualizado con éxito.");
    }
    catch (Exception ex)
    {
        _logManagement.ExceptionLog(ex, "Error al actualizar el Regimen Fiscal con uso de CFDi", "UpdateRegimenesFiscalesConUsosCFDI");
        return new GeneralResponse(false, $"Error al actualizar la relación: {ex.Message}");
    }
}

    
    public async Task<GeneralResponse> UpdateCatalogo(int id, CatalogoSATDTOCreateOrUpdateDTO catalogoSat)
    {
        try
        {
            var catalogo = await _context.CatalogoSats.SingleOrDefaultAsync(c => c.Id == id);
            if (catalogo == null)
            {
                return new GeneralResponse(false, "Catalogo no encontrado");
            }

            if (!catalogo.Activo)
            {
                return new GeneralResponse(false, "No se puede editar el catalogo. El catalogo esta inactivo.");
            }

            if (!string.IsNullOrWhiteSpace(catalogoSat.Codigo)) catalogo.Codigo = catalogoSat.Codigo;
            if (!string.IsNullOrWhiteSpace(catalogoSat.Descripcion)) catalogo.Descripcion = catalogoSat.Descripcion;
            if (!string.IsNullOrWhiteSpace(catalogoSat.TipoCatalogo)) catalogo.TipoCatalogo = catalogoSat.TipoCatalogo;

            _context.CatalogoSats.Update(catalogo);
            await _context.SaveChangesAsync();
            
            _logManagement.ActivityLog(
                "CatalogoSAT", 
                "UpdateCatalogo", 
                id, 
                catalogoSat.Codigo, 
                "Catalogo actualizado."
            );

            return new GeneralResponse(true, "Catalogo actualizado con exito");
        }
        catch (Exception ex)
        {
            _logManagement.ExceptionLog(ex, "Error al actualizar el catalogo", "UpdateCatalogo");
            return new GeneralResponse(false, $"Error al actualizar el catalogo: {ex.Message}");
        }
    }

    public async Task<GeneralResponse> StatusRegimenesFiscalesConUsosCFDI(int id, int status)
    {
        try
        {
            var rfucfdi = await _context.RegimenFiscalUsoCfdis.SingleOrDefaultAsync(c => c.Id == id);
            if (rfucfdi == null)
            {
                return new GeneralResponse(false, "Regimen Fiscal con uso de CFDi no encontrado");
            }

            if (status == 0)
            {
                rfucfdi.Activo = false;
            }
            else if (status == 1)
            {
                rfucfdi.Activo = true;
            }
            else
            {
                return new GeneralResponse(false, "Valor de estado no valido.");
            }

            _context.RegimenFiscalUsoCfdis.Update(rfucfdi);
            await _context.SaveChangesAsync();
            
            string action = status == 0 ? "desactivado" : "activado";
            _logManagement.ActivityLog("RegimenFiscalUsoCFDI", "StatusRegimenesFiscalesConUsosCFDI", id, rfucfdi.Id.ToString(), $"Regimen Fiscal con uso de CFDi {action}.");
            return new GeneralResponse(true, $"Regimen Fiscal con uso de CFDi {action} exitosamente.");
        }
        catch (Exception ex)
        {
            _logManagement.ExceptionLog(ex, "Error al cambiar estado del Regimen Fiscal con uso de CFDi", "StatusRegimenesFiscalesConUsosCFDI");
            return new GeneralResponse(false, $"Se produjo un error al cambiar el estado del Regimen Fiscal con uso de CFDi: {ex.Message}");
        }
    }
    
    public async Task<GeneralResponse> StatusCatalogo(int id, int status)
    {
        try
        {
            var catalogo = await _context.CatalogoSats.SingleOrDefaultAsync(c => c.Id == id);
            if (catalogo == null)
            {
                return new GeneralResponse(false, "Catalogo no encontrado");
            }

            if (status == 0)
            {
                catalogo.Activo = false;
            }
            else if (status == 1)
            {
                catalogo.Activo = true;
            }
            else
            {
                return new GeneralResponse(false, "Valor de estado no valido.");
            }

            _context.CatalogoSats.Update(catalogo);
            await _context.SaveChangesAsync();
            
            string action = status == 0 ? "desactivado" : "activado";
            _logManagement.ActivityLog("CatalogoSAT", "StatusCatalogo", id, catalogo.Codigo, $"Regimen Fiscal con uso de CFDi {action}.");
            return new GeneralResponse(true, $"Catalogo {action} exitosamente.");
        }
        catch (Exception ex)
        {
            _logManagement.ExceptionLog(ex, "Error al cambiar estado del catalogo", "StatusCatalogo");
            return new GeneralResponse(false, $"Se produjo un error al cambiar el estado del usuario: {ex.Message}");
        }
    }
}
}