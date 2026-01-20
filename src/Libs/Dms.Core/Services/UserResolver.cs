using Dms.Core.Extensions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Dms.Core.Services
{
    public class UserResolver : IUserResolver
    {
        private readonly IHttpContextAccessor _context;

        public UserResolver(IHttpContextAccessor context)
        {
            _context = context;
        }
        public ClaimsPrincipal User => _context?.HttpContext.User;
        public Guid? TenantId => User.GetTenantId();
        public Guid? UserId => User.GetUserId();
        public Guid? EmployeeId => User.GetEmployeeId();
        public string Role => User.GetRole();
        public bool IsAdmin => User.HasRole("Admin");
        public bool IsClinicAdmin => User.HasRole("ClinicAdmin");

        public bool HasPermission(string permissionName)
        {
            return User.HasPermission(permissionName);
        }
    }
}
