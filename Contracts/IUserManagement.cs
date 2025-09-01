using AkFacturacionAPI.DTOs;
using System.Threading.Tasks;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Contracts
{
    public interface IUserManagement
    {
        Task<GeneralResponse> UpdateUser(int id, UserUpdateDTO userUpdateDTO);
        Task<UserListResponse> GetUsersByStatus(int status);
        Task<GeneralResponse> ChangeUserStatus(int id, int status);
        Task<GeneralResponse> RetrievePassword(string email);
        Task<GeneralResponse> ChangePassword(ChangePasswordDTO changePasswordDTO);
    }
}