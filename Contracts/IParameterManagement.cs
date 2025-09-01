using AkFacturacionAPI.DTOs;
using static AkFacturacionAPI.DTOs.ServiceResponses;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AkFacturacionAPI.Contracts
{
    public interface IParameterManagement
    {
        Task<GeneralResponse> CreateParameter(ParameterCreateOrUpdateDTO parameterDTO);
        Task<GeneralResponse> UpdateParameter(int parameterId, ParameterCreateOrUpdateDTO parameterDTO);
        Task<GeneralResponse> DeleteParameter(int parameterId);
        Task<ParameterResponse> GetParameters();
        Task<ParameterDTO> GetParameterById(int parameterId);
        Task<string> GetParamValueByName(string paramName);

    }
}