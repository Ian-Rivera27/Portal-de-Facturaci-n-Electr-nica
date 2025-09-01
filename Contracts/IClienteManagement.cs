using System.Collections.Generic;
using System.Threading.Tasks;
using AkFacturacionAPI.DTOs;
using static AkFacturacionAPI.DTOs.ServiceResponses;


namespace AkFacturacionAPI.Contracts
{
    public interface IClienteManagement
    {
        Task<ClienteListResponse> GetAllClientes(int status);
        Task<GeneralResponse> InsertCliente(ClienteCreateOrUpdateDTO clienteDTO);
        Task<GeneralResponse> UpdateCliente(int id, ClienteCreateOrUpdateDTO clienteDTO);
        Task<GeneralResponse> StatusCliente(int id, int Status);
    }
}

