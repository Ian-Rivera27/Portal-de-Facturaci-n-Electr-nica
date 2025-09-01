using AkFacturacionAPI.DTOs;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Contracts
{
    public interface IUsosCFDiManagement
    {
        Task<GeneralResponse> CreateUsosCFDi(UsoCDFiCreateorUpdateDTO usoCFDiDTO);
        Task<UsosCFDiListResponse> GetUsosCFDi(int status);
        Task<GeneralResponse> UpdateUsoCFDI(int id, UsoCDFiCreateorUpdateDTO usoCFDiDTO);
        Task<GeneralResponse> StatusUsoCFDi(int id, int status);
    }
}