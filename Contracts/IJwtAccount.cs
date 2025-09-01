using AkFacturacionAPI.DTOs;
using System.Threading.Tasks;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Contracts
{
    public interface IJwtAccount
    {
        Task<GeneralResponse> Register(UserRegisterDTO userDTO);
        Task<LoginResponse> Login(LoginDTO loginDTO);
    }
}