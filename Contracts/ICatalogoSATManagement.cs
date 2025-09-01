using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Contracts
{
public interface ICatalogoSATManagement
{
    Task<GeneralResponse> CreateCatalogoSAT(CatalogoSATDTOCreateOrUpdateDTO catalogoSat);
    Task<GeneralResponse> CreateRegimenFiscalUsoCFDI(RegimenFiscalUsoCFDiCreateOrUpdateDTO regimenFiscalUsoCFDiDTO);
    Task<RegimenFiscalUsoCFDiListResponse> GetRegimenesFiscalesConUsosCFDI(int status);
    Task<CatalogoSATListResponse> GetCatalogoSAT(int status);
    Task<GeneralResponse> UpdateCatalogo(int id, CatalogoSATDTOCreateOrUpdateDTO catalogoSat);

    Task<GeneralResponse> UpdateRegimenesFiscalesConUsosCFDI(int id, RegimenFiscalUsoCFDiCreateOrUpdateDTO regimenFiscalUsoCfDiDTO);
    Task<GeneralResponse> StatusRegimenesFiscalesConUsosCFDI(int id, int status);
    Task<GeneralResponse> StatusCatalogo(int id, int status);
}
}