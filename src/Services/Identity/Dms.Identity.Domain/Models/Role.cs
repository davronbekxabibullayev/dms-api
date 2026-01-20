using Microsoft.AspNetCore.Identity;

namespace Dms.Identity.Domain.Models
{
    public class Role : IdentityRole<Guid>
    {
        public string DisplayName { get; set; }
    }
}
