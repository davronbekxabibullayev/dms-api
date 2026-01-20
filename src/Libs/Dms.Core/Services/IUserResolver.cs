using System.Security.Claims;

namespace Dms.Core.Services
{
    public interface IUserResolver
    {
        Guid? UserId { get; }
        Guid? EmployeeId { get; }
        Guid? TenantId { get; }
        ClaimsPrincipal User { get; }
        string Role { get; }
        bool IsAdmin { get; }
        bool IsClinicAdmin { get; }
        bool HasPermission(string permissionName);
    }
}
