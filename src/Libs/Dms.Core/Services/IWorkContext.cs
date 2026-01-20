namespace Dms.Core.Services
{
    public interface IWorkContext
    {
        public Guid? UserId { get; }
        public Guid? EmployeeId { get; }
        public Guid? TenantId { get; }
        public string Role { get; }
        public string UserName { get; }
        public bool IsAdmin { get; }
        public bool IsClinicAdmin { get; }
        public bool HasPermission(string permissionName);
    }
}
