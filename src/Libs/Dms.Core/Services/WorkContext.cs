using Dms.Core.Extensions;

namespace Dms.Core.Services
{
    public class WorkContext : IWorkContext
    {
        private readonly IUserResolver _userResolverService;

        public WorkContext(IUserResolver userResolverService)
        {
            _userResolverService = userResolverService ?? throw new ArgumentNullException(nameof(userResolverService));
        }

        public Guid? UserId => _userResolverService.UserId;
        public Guid? EmployeeId => _userResolverService.EmployeeId;
        public Guid? TenantId => _userResolverService.TenantId;
        public string Role => _userResolverService.Role;
        public string UserName => _userResolverService.User?.GetUserName();
        public bool IsAdmin => _userResolverService.IsAdmin;
        public bool IsClinicAdmin => _userResolverService.IsClinicAdmin;

        public bool HasPermission(string permissionName)
        {
            return _userResolverService.HasPermission(permissionName);
        }
    }
}
