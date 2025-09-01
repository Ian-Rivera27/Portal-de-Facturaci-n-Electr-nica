using AkFacturacionAPI.DTOs;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Contracts
{
    public interface IRegimenFiscalManagement
    {
        Task<GeneralResponse> CreateRegimenFiscal(RegimenFiscalUpdateOrCreateDTO regimenFiscalDTO);
        Task<RegimenFiscalListResponse> GetRegimenFiscal(int status);
        Task<GeneralResponse> UpdateRegimenFiscal(int id, RegimenFiscalUpdateOrCreateDTO regimenFiscalDTO);
        Task<GeneralResponse> StatusRegimenFiscal(int id, int status);
    }
}