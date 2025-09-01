namespace AkFacturacionAPI.DTOs;

public class RolePermissionCreateOrUpdateDTO
{
    public string UserType { get; set; }
    public List<PermissionCreateOrUpdateDTO> Permissions { get; set; }
}

public class PermissionCreateOrUpdateDTO
{
    public int ScreenId { get; set; }
    public bool HasAccess { get; set; }
    public bool CanEdit { get; set; }
}

public class UserTypeWithPermissionsDTO
{
    public int TipoUsuarioId { get; set; }
    public string TipoDeUsuario { get; set; }
    public bool Activo { get; set; }
    public List<PermissionDTO> Permissions { get; set; }
}

public class PermissionDTO
{
    public int ScreenId { get; set; }
    public string ScreenName { get; set; }
    public bool HasAccess { get; set; }
    public bool CanEdit { get; set; }
}

public class UserPermissionDTO
{
    public int Id { get; set; }
    public string ScreenName { get; set; }
    public bool CanEdit { get; set; }
}
