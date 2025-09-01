using AkFacturacionAPI.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AkFacturacionAPI.Filters
{
    public class PermissionAttribute : TypeFilterAttribute
    {
        public PermissionAttribute(string screenName, bool requireEditPermission = false) : base(typeof(PermissionFilter))
        {
            Arguments = new object[] { screenName, requireEditPermission };
        }
    }

    public class PermissionFilter : IAsyncAuthorizationFilter
    {
        private readonly string _screenName;
        private readonly bool _requireEditPermission;
        private readonly IRoleManagement _roleManagement;

        public PermissionFilter(string screenName, bool requireEditPermission, IRoleManagement roleManagement)
        {
            _screenName = screenName;
            _requireEditPermission = requireEditPermission;
            _roleManagement = roleManagement;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var userIdClaim = context.HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                context.Result = new ForbidResult();
                return;
            }

            var userId = int.Parse(userIdClaim.Value); 
            var permissions = await _roleManagement.GetUserPermissions(userId); 

            Console.WriteLine($"UserId: {userId}");
            Console.WriteLine("Permissions Retrieved:");
            foreach (var perm in permissions)
            {
                Console.WriteLine($"Screen: {perm.ScreenName}, CanEdit: {perm.CanEdit}");
            }

            var screenPermission = permissions.FirstOrDefault(p => p.ScreenName == _screenName);

            if (screenPermission == null || 
                (_requireEditPermission && !screenPermission.CanEdit))
            {
                Console.WriteLine($"Permission denied for screen {_screenName}");
                context.Result = new ForbidResult();
                return;
            }
        }
    }
}
