using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using static AkFacturacionAPI.DTOs.ServiceResponses;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace AkFacturacionAPI.Repositories
{
    public class RoleManagementRepository : IRoleManagement
    {
        private readonly sAkBillingPDbContext _context;
        private readonly LogManagement _logManagement;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RoleManagementRepository(sAkBillingPDbContext context, LogManagement logManagement,  IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logManagement = logManagement;
            _httpContextAccessor = httpContextAccessor;
        }
        
        public async Task<GeneralResponse> CreateUserType(RolePermissionCreateOrUpdateDTO rolePermissionDTO)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        var existingRole = await _context.TipoUsuarios
            .FirstOrDefaultAsync(tu => tu.TipoDeUsuario == rolePermissionDTO.UserType);

        if (existingRole != null)
        {
            if (!existingRole.Activo)
            {
                return new GeneralResponse(false, "Ya existe un rol con ese nombre y se encuentra deshabilitado.");
            }
            else
            {
                return new GeneralResponse(false, "El rol ingresado ya existe actualmente.");
            }
        }
        
        if (!rolePermissionDTO.Permissions.Any(p => p.HasAccess))
        {
            return new GeneralResponse(false, "Debe asignar por lo menos un permiso visualización de pantallas.");
        }
        
        var newRole = new TipoUsuario
        {
            TipoDeUsuario = rolePermissionDTO.UserType,
            Activo = true
        };

        await _context.TipoUsuarios.AddAsync(newRole);
        await _context.SaveChangesAsync();
        
        var permisos = rolePermissionDTO.Permissions
            .Where(p => p.HasAccess)
            .Select(p => new Permiso
            {
                PantallaId = p.ScreenId,
                TipoUsuarioId = newRole.Id,
                RealizaCambios = p.CanEdit
            }).ToList();

        await _context.Permisos.AddRangeAsync(permisos);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();
        
        _logManagement.ActivityLog(
            "TipoUsuarios", 
            "Create", 
            newRole.Id, 
            rolePermissionDTO.UserType, 
            "Tipo de usuario y permisos creados exitosamente."
        );


        return new GeneralResponse(true, "Tipo de usuario y permisos creados exitosamente.");
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        _logManagement.ExceptionLog(ex, "Error al crear el tipo de usuario.", "CreateUserType");
        return new GeneralResponse(false, "Error al crear el tipo de usuario: " + ex.Message);
    }
}

        public async Task<IEnumerable<UserPermissionDTO>> GetUserPermissions(int userId)
        {
            var user = await _context.Usuarios
                .Include(u => u.TipoUsuario) 
                .SingleOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                
                return Enumerable.Empty<UserPermissionDTO>();
            }
            
            var userType = await _context.TipoUsuarios
                .SingleOrDefaultAsync(tu => tu.Id == user.TipoUsuarioId && tu.Activo);

            if (userType == null)
            {
                return Enumerable.Empty<UserPermissionDTO>();
            }
            
            var permissions = await _context.Permisos
                .Where(p => p.TipoUsuarioId == userType.Id)
                .Select(p => new UserPermissionDTO
                {
                    ScreenName = p.Pantalla.NombrePantalla,
                    CanEdit = p.RealizaCambios
                }).ToListAsync();

            return permissions;
        }

public async Task<GeneralResponse> UpdateUserType(int roleId, RolePermissionCreateOrUpdateDTO rolePermissionDTO)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        var userType = await _context.TipoUsuarios
            .FirstOrDefaultAsync(t => t.Id == roleId && t.Activo);

        if (userType == null)
        {
            return new GeneralResponse(false, "El tipo de usuario no existe o está inactivo.");
        }
        
        foreach (var permissionDTO in rolePermissionDTO.Permissions)
        {
            if (permissionDTO.CanEdit && !permissionDTO.HasAccess)
            {
                return new GeneralResponse(false, "No se puede otorgar permiso de edición sin acceso.");
            }
        }
        
        var existingPermissions = await _context.Permisos
            .Where(p => p.TipoUsuarioId == roleId)
            .ToListAsync();
        
        foreach (var permissionDTO in rolePermissionDTO.Permissions)
        {
            var existingPermission = existingPermissions
                .FirstOrDefault(p => p.PantallaId == permissionDTO.ScreenId);

            if (permissionDTO.HasAccess)
            {
                if (existingPermission != null)
                {
                    existingPermission.RealizaCambios = permissionDTO.CanEdit;
                }
                else
                {
                    var newPermission = new Permiso
                    {
                        TipoUsuarioId = roleId,
                        PantallaId = permissionDTO.ScreenId,
                        RealizaCambios = permissionDTO.CanEdit
                    };
                    _context.Permisos.Add(newPermission);
                }
            }
            else
            {
                if (existingPermission != null)
                {
                    _context.Permisos.Remove(existingPermission);
                }
            }
        }
        
        var hasViewPermission = await _context.Permisos
            .AnyAsync(p => p.TipoUsuarioId == roleId);

        if (!hasViewPermission)
        {
            return new GeneralResponse(false, "Debe asignar por lo menos un permiso visualización de pantallas.");
        }
        
        userType.TipoDeUsuario = rolePermissionDTO.UserType;
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();
        
        _logManagement.ActivityLog(
            "TipoUsuarios", 
            "Update", 
            roleId, 
            rolePermissionDTO.UserType, 
            "Tipo de usuario y permisos actualizados."
        );


        return new GeneralResponse(true, "Tipo de usuario y permisos actualizados exitosamente.");
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        _logManagement.ExceptionLog(ex, "Error al actualizar el tipo de usuario.", "UpdateUserType");
        return new GeneralResponse(false, "Error al actualizar el tipo de usuario: " + ex.Message);
    }
}


        public async Task<GeneralResponse> ChangeUserTypeStatus(int tipoUsuarioId, int status)
        {
            try
            {
                var tipoUsuario = await _context.TipoUsuarios.SingleOrDefaultAsync(tu => tu.Id == tipoUsuarioId);
                if (tipoUsuario == null)
                {
                    return new GeneralResponse(false, "Tipo de usuario no encontrado.");
                }

                if (status == 0)
                {
                    var usuariosConEsteTipo = await _context.Usuarios.AnyAsync(u => u.TipoUsuarioId == tipoUsuarioId);
                    if (usuariosConEsteTipo)
                    {
                        return new GeneralResponse(false, "No se puede desactivar el tipo de usuario porque uno o más usuarios están asignados a este tipo. Actualice a esos usuarios a otro tipo de usuario para poder desactivarlo.");
                    }

                    tipoUsuario.Activo = false;
                }
                else if (status == 1)
                {
                    tipoUsuario.Activo = true;
                }
                else
                {
                    return new GeneralResponse(false, "Estado inválido.");
                }

                _context.TipoUsuarios.Update(tipoUsuario);
                await _context.SaveChangesAsync();

                string action = status == 0 ? "desactivado" : "activado";
                _logManagement.ActivityLog(
                    "TipoUsuarios", 
                    action, 
                    tipoUsuarioId, 
                    tipoUsuario.TipoDeUsuario, 
                    $"Tipo de usuario {action}."
                );

                return new GeneralResponse(true, $"Tipo de usuario {action} exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al cambiar el estado del tipo de usuario.", "ChangeUserTypeStatus");
                return new GeneralResponse(false, $"Ocurrió un error al cambiar el estado del tipo de usuario: {ex.Message}");
            }
        }
        public async Task<UserTypeListResponse> GetUserTypes(int status)
        {
            try
            {
                IQueryable<TipoUsuario> query = _context.TipoUsuarios
                    .Include(tu => tu.Permisos)
                    .ThenInclude(p => p.Pantalla);

                if (status == 0)
                {
                    query = query.Where(tu => !tu.Activo);
                }
                else if (status == 1)
                {
                    query = query.Where(tu => tu.Activo);
                }

                var userTypesWithPermissions = await query.Select(tu => new UserTypeWithPermissionsDTO
                {
                    TipoUsuarioId = tu.Id,
                    TipoDeUsuario = tu.TipoDeUsuario,
                    Activo = tu.Activo,
                    Permissions = tu.Permisos.Select(p => new PermissionDTO
                    {
                        ScreenId = p.PantallaId,
                        ScreenName = p.Pantalla.NombrePantalla,
                        HasAccess = p.RealizaCambios,
                        CanEdit = p.RealizaCambios
                    }).ToList()
                }).ToListAsync();

                if (userTypesWithPermissions == null || !userTypesWithPermissions.Any())
                {
                    return new UserTypeListResponse(false, "No se encontraron tipos de usuarios.", null);
                }

                return new UserTypeListResponse(true, "Tipos de usuarios recuperados con éxito", userTypesWithPermissions);
            }
            catch (Exception ex)
            {
                return new UserTypeListResponse(false, $"Se produjo un error al recuperar los tipos de usuario: {ex.Message}", null);
            }
        }
    }
}