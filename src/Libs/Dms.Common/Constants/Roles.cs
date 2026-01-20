namespace Dms.Common.Constants
{
    public static class RoleName
    {
        public const string Admin = "admin";
        public const string ClinicAdmin = "clinic_admin";
        public const string Employee = "employee";
        public const string Patient = "patient";
    }

    public readonly struct Roles
    {
        public static readonly RoleInfo ADMIN = new RoleInfo(Guid.Parse("01ff0288-a973-4fe2-a93b-0c4fd4df0af1"), RoleName.Admin, RoleName.Admin.ToUpper());
        public static readonly RoleInfo CLINIC_ADMIN = new RoleInfo(Guid.Parse("01ff0281-a973-4fe2-a93b-0c4fd4df0af2"), RoleName.ClinicAdmin, RoleName.ClinicAdmin.ToUpper());
        public static readonly RoleInfo EMPLOYEE = new RoleInfo(Guid.Parse("01ff0284-a973-4fe2-a93b-0c4fd4df0af5"), RoleName.Employee, RoleName.Employee.ToUpper());
        public static readonly RoleInfo PATIENT = new RoleInfo(Guid.Parse("01ff0286-a973-4fe2-a93b-0c4fd4df0af7"), RoleName.Patient, RoleName.Patient.ToUpper());
    }

    public readonly struct RoleInfo
    {
        public RoleInfo(Guid Id, string Name, string NormilizedName)
        {
            this.Id = Id;
            this.Name = Name;
            this.NormilizedName = NormilizedName;
        }
        public Guid Id { get; }
        public string Name { get; }
        public string NormilizedName { get; }
    }
}
