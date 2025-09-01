using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Contracts
{
    public interface IProspectoManagement
    {
        Task<ProspectoListResponse> GetProspectos(int status);
        Task<GeneralResponse> CreateProspecto(ProspectoCreateOrUpdateDTO prospectoDTO);
        Task<GeneralResponse> UpdateProspecto(int id, ProspectoCreateOrUpdateDTO prospectoDTO);
        Task<GeneralResponse> StatusProspecto(int id, int status);
    }
}