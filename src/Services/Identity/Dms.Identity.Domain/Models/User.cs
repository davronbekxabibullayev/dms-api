using Microsoft.AspNetCore.Identity;

namespace Dms.Identity.Domain.Models
{
    public class User : IdentityUser<Guid>
    {
        public string Avatar { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid? ClinicId { get; set; }
    }
}
