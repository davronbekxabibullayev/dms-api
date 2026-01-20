
using Dms.Core.Constants;
using System.Security.Claims;

namespace Dms.Core.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid? GetUserId(this ClaimsPrincipal principal)
        {
            if (principal == null)
                return null;
            var idStr = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(idStr, out var parsedId))
            {
                return null;
            }
            return parsedId;
        }

        public static string GetUserName(this ClaimsPrincipal principal)
            => principal.FindFirst(ClaimTypes.Name)?.Value;

        public static string GetCulture(this ClaimsPrincipal principal)
            => principal.FindFirst("culture")?.Value;

        public static string GetRole(this ClaimsPrincipal principal)
            => principal.FindFirst(ClaimTypes.Role)?.Value ?? principal.FindFirst("role")?.Value;
        public static bool HasRole(this ClaimsPrincipal principal, string roleName)
           => principal.FindFirst(ClaimTypes.Role)?.Value == roleName || principal.FindFirst("role")?.Value == roleName;

        public static bool HasPermission(this ClaimsPrincipal principal, string permissionName)
           => principal.FindFirst(DmsClaimTypes.Permission)?.Value == permissionName || principal.FindFirst("permission")?.Value == permissionName;

        public static Guid? GetTenantId(this ClaimsPrincipal principal)
        {
            if (!Guid.TryParse(principal.FindFirst(DmsClaimTypes.TenantId)?.Value, out var tenantId))
            {
                return null;
            }
            return tenantId;
        }

        public static Guid? GetPersonId(this ClaimsPrincipal principal)
        {
            if (!Guid.TryParse(principal.FindFirst(DmsClaimTypes.PersonId)?.Value, out var personId))
            {
                return null;
            }

            return personId;
        }

        public static Guid? GetEmployeeId(this ClaimsPrincipal principal)
        {
            if (!Guid.TryParse(principal.FindFirst(DmsClaimTypes.EmployeeId)?.Value, out var employeeId))
            {
                return null;
            }

            return employeeId;
        }
    }
}
