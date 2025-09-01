using AkFacturacionAPI.DTOs;
using static AkFacturacionAPI.DTOs.ServiceResponses;
using System.Threading.Tasks;

namespace AkFacturacionAPI.Contracts
{
    public interface IRoleManagement
    {
        Task<GeneralResponse> CreateUserType(RolePermissionCreateOrUpdateDTO rolePermissionDTO);
        Task<IEnumerable<UserPermissionDTO>> GetUserPermissions(int userId);
        Task<GeneralResponse> UpdateUserType(int roleId, RolePermissionCreateOrUpdateDTO rolePermissionDTO);
        Task<GeneralResponse> ChangeUserTypeStatus(int tipoUsuarioId, int status);
        Task<UserTypeListResponse>GetUserTypes (int status);
    }
}